using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class AddProjectFormData
    {
        public string? Id { get; set; }

        public string? Image { get; set; }

        [Required]
        [Display(Name = "Project Name")]
        public string ProjectName { get; set; } = null!;

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        public int StatusId { get; set; }

        [Required]
        [Display(Name = "Client")]
        public string ClientId { get; set; } = null!;

        [Required]
        [Display(Name = "Budget")]
        [DataType(DataType.Currency)]
        [Range(0, double.MaxValue, ErrorMessage = "Budget must be a positive number")]
        public decimal Budget { get; set; }

        [Display(Name = "Team Members")]
        public List<string> TeamMemberIds { get; set; } = new List<string>();
    }
}
