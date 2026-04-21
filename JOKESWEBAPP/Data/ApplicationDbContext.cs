using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using JOKESWEBAPP.Models;

namespace JOKESWEBAPP.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<JOKESWEBAPP.Models.Jokes> Jokes { get; set; } = default!;
        public DbSet<JOKESWEBAPP.Models.UserJokeLike> UserJokeLikes { get; set; } = default!;
        public DbSet<JOKESWEBAPP.Models.JokeComment> JokeComments { get; set; } = default!;
    }
}
