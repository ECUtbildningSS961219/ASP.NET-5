using System.ComponentModel.DataAnnotations;

namespace Data.Entities
{
    public class ClientEntity
    {
        [Key]
        public string Id { get; set; } = null!;
        
        [Required]
        public string Name { get; set; } = null!;
        
        public string? Description { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public DateTime? UpdatedAt { get; set; }

        public virtual ICollection<ProjectEntity> Projects { get; set; } = new List<ProjectEntity>();
    }
} 