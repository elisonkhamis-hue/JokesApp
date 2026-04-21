using System.ComponentModel.DataAnnotations;

namespace JOKESWEBAPP.Models
{
    public class UserJokeLike
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; } = null!;

        public int JokeId { get; set; }

        public DateTime LikedAt { get; set; } = DateTime.UtcNow;

        public Jokes? Joke { get; set; }
    }
}