using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        [cite_start][Required(ErrorMessage = "Name is required")] [cite: 33]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [cite_start][EmailAddress(ErrorMessage = "Invalid email format")] [cite: 33]
        public string Email { get; set; } = string.Empty;
    }
}