using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Entities
{
    public class TeamMemberEntity
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string JobTitle { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public string? ProfileImage { get; set; }

        public TeamMemberAddressEntity Address { get; set; } = new TeamMemberAddressEntity();
        public virtual ICollection<ProjectEntity> Projects { get; set; } = new List<ProjectEntity>();
    }
}
