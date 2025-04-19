using Domain.CommonModels;
using Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace AlphaV2.Models
{
    public class ProjectViewModel
    {
        public ProjectViewModel()
        {
            AddProject = new AddProjectForm();
            TeamMembers = new List<Member>();
            Clients = new List<Client>();
            Projects = new ProjectResult<IEnumerable<Project>>();
        }

        public AddProjectForm AddProject { get; set; }
        public ProjectResult<IEnumerable<Project>> Projects { get; set; }
        public List<Member> TeamMembers { get; set; }
        public List<Client> Clients { get; set; }
    }

    public class AddProjectForm
    {
        public AddProjectForm()
        {
            ProjectName = string.Empty;
            Description = string.Empty;
            StartDate = DateTime.Today;
            EndDate = DateTime.Today.AddDays(30);
            StatusId = 1;
            ClientName = string.Empty;
            Budget = 0;
            TeamMemberIds = new List<string>();
        }

        [Required]
        [Display(Name = "Project Name")]
        public string ProjectName { get; set; }

        [Display(Name = "Project Description")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        [Display(Name = "Project Status")]
        public int StatusId { get; set; }

        [Required]
        [Display(Name = "Client Name")]
        public string ClientName { get; set; }

        [Display(Name = "Client")]
        public string? ClientId { get; set; }

        [Required]
        [Display(Name = "Budget")]
        [DataType(DataType.Currency)]
        [Range(0, double.MaxValue, ErrorMessage = "Budget must be a positive number")]
        public decimal Budget { get; set; }

        public string? Image { get; set; }
        public List<string> TeamMemberIds { get; set; }
        public string? Id { get; set; }
        public string? Status { get; set; }
    }
}
