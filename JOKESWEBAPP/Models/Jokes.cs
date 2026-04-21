using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace JOKESWEBAPP.Models
{
    public class Jokes
    {
        public int Id { get; set; }

        [Display(Name = "Question")]
        public string? JokeQuestion { get; set; }

        [Display(Name = "Answer")]
        public string? JokeAnswer { get; set; }

        // Total likes count (cached for convenience)
        public int Likes { get; set; }

        // Navigation for user-specific likes
        public ICollection<UserJokeLike>? UserLikes { get; set; }
    }
}
