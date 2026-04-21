using JOKESWEBAPP.Data;
using JOKESWEBAPP.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace JOKESWEBAPP.Controllers
{
    public class JokesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JokesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Jokes/ShowSearchResults
        public async Task<IActionResult> ShowSearchResults(string JokesQuestion)
        {
            if (string.IsNullOrWhiteSpace(JokesQuestion))
            {
                return View(new List<Jokes>());
            }

            var results = await _context.Jokes
                .Where(j => j.JokeQuestion != null && EF.Functions.Like(j.JokeQuestion, $"%{JokesQuestion}%"))
                .ToListAsync();

            return View(results);
        }

        // GET: Jokes
        public async Task<IActionResult> Index()
        {
            var jokes = await _context.Jokes
                .Include(j => j.UserLikes)
                .ToListAsync();

            // Ensure Likes count reflects actual user likes
            foreach (var j in jokes)
            {
                j.Likes = j.UserLikes?.Count ?? 0;
            }

            // Build a set of joke IDs liked by the current user so the view can render like/unlike state
            var likedIds = new System.Collections.Generic.HashSet<int>();
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                // Query user's likes and convert to a HashSet for O(1) lookups in the view
                var userLikedList = await _context.UserJokeLikes
                    .Where(ul => ul.UserId == userId)
                    .Select(ul => ul.JokeId)
                    .ToListAsync();

                likedIds = new System.Collections.Generic.HashSet<int>(userLikedList);
            }

            // Pass liked IDs to the view via ViewBag (minimal change; could use a view model instead)
            ViewBag.LikedJokeIds = likedIds;

            return View(jokes);
        }

        public async Task<IActionResult> ShowSearchForm()
        {
            return View();
        }

        [Authorize]
        public IActionResult Profile()
        {
            // Ensure user is authenticated (the attribute guarantees this) and pass email/userId to the view
            var email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? string.Empty;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            ViewBag.Email = email;
            ViewBag.UserId = userId;
            return View();
        }

        // POST: Jokes/Like/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Like(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var joke = await _context.Jokes.FindAsync(id);
            if (joke == null)
                return NotFound();

            // Check if the user already liked this joke
            var existing = await _context.UserJokeLikes
                .FirstOrDefaultAsync(ul => ul.JokeId == id && ul.UserId == userId);

            bool likedAfter;
            if (existing != null)
            {
                // User already liked; remove like (toggle behavior)
                _context.UserJokeLikes.Remove(existing);
                joke.Likes = Math.Max(0, joke.Likes - 1);
                likedAfter = false;
            }
            else
            {
                // Add like
                var like = new JOKESWEBAPP.Models.UserJokeLike
                {
                    JokeId = id,
                    UserId = userId,
                    LikedAt = DateTime.UtcNow
                };
                _context.UserJokeLikes.Add(like);
                joke.Likes += 1;
                likedAfter = true;
            }

            await _context.SaveChangesAsync();

            // If request is AJAX, return JSON including whether the current user now likes the joke
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { likes = joke.Likes, liked = likedAfter });
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Jokes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            // Load joke with related comments and likes
            var jokes = await _context.Jokes
                .Include(j => j.UserLikes)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (jokes == null)
                return NotFound();

            // Ensure Likes count is accurate
            jokes.Likes = jokes.UserLikes?.Count ?? 0;

            // Load comments for this joke
            var comments = await _context.JokeComments
                .Where(c => c.JokeId == id)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            // Pass comments to the view via ViewBag (could use view model)
            ViewBag.Comments = comments;

            return View(jokes);
        }

        // POST: Jokes/AddComment
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> AddComment(int jokeId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return BadRequest("Comment cannot be empty.");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var joke = await _context.Jokes.FindAsync(jokeId);
            if (joke == null)
                return NotFound();

            var comment = new JOKESWEBAPP.Models.JokeComment
            {
                JokeId = jokeId,
                UserId = userId,
                UserEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name,
                Content = content,
                CreatedAt = DateTime.UtcNow
            };

            _context.JokeComments.Add(comment);
            await _context.SaveChangesAsync();

            // If AJAX, return JSON for client to append
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new
                {
                    id = comment.Id,
                    userEmail = comment.UserEmail,
                    content = comment.Content,
                    createdAt = comment.CreatedAt.ToString("u")
                });
            }

            return RedirectToAction(nameof(Details), new { id = jokeId });
        }

        // GET: Jokes/Create
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Jokes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create([Bind("Id,JokeQuestion,JokeAnswer")] Jokes jokes)
        {
            if (ModelState.IsValid)
            {
                _context.Add(jokes);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(jokes);
        }

        // GET: Jokes/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var jokes = await _context.Jokes.FindAsync(id);
            if (jokes == null)
                return NotFound();

            return View(jokes);
        }

        // POST: Jokes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, [Bind("Id,JokeQuestion,JokeAnswer")] Jokes jokes)
        {
            if (id != jokes.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(jokes);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JokesExists(jokes.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(jokes);
        }

        // GET: Jokes/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var jokes = await _context.Jokes
                .FirstOrDefaultAsync(m => m.Id == id);

            if (jokes == null)
                return NotFound();

            return View(jokes);
        }

        // POST: Jokes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var jokes = await _context.Jokes.FindAsync(id);
            if (jokes != null)
            {
                _context.Jokes.Remove(jokes);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool JokesExists(int id)
        {
            return _context.Jokes.Any(e => e.Id == id);
        }
    }

}
