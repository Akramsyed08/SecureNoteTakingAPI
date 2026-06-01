using System.ComponentModel.DataAnnotations;

namespace SecureNoteTakingAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [MinLength(4)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public List<Note> Notes { get; set; } = new();
    }
}