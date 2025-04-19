using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class Client
    {
        public string Id { get; set; } = null!;

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
        public string Name { get; set; } = null!;

        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        public string? Phone { get; set; }

        [StringLength(100, ErrorMessage = "Company name cannot be longer than 100 characters")]
        public string? Company { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
} 