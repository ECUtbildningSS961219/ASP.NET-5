using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace Data.Entities
{
    public class ProjectEntity
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string? Image { get; set; }

        [Required]
        public string ProjectName { get; set; } = null!;

        public string? Description { get; set; }

        [Column(TypeName = "date")]
        public DateTime StartDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime EndDate { get; set; }

        public DateTime Created { get; set; } = DateTime.Now;

        [ForeignKey(nameof(Status))]
        public int StatusId { get; set; }

        [ForeignKey("Client")]
        public string? ClientId { get; set; }

        public decimal Budget { get; set; }

        public virtual StatusEntity Status { get; set; } = null!;

        public ClientEntity Client { get; set; } = null!;

        public virtual ICollection<TeamMemberEntity> Members { get; set; } = new List<TeamMemberEntity>();
    }
}
