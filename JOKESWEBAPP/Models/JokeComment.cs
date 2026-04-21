using System;
using System.ComponentModel.DataAnnotations;

namespace JOKESWEBAPP.Models
{
    // Represents a user comment on a joke
    public class JokeComment
    {
        public int Id { get; set; }

        // FK to Jokes
        public int JokeId { get; set; }

        // Id of the user who posted the comment
        public string UserId { get; set; } = null!;

        // Optional email snapshot to display with the comment
        public string? UserEmail { get; set; }

        [Required]
        [Display(Name = "Comment")]
        public string Content { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Jokes? Joke { get; set; }
    }
}
