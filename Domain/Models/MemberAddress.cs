using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class MemberAddress
    {
        [Required, StringLength(250)]
        public string? StreetName { get; set; }

        [Required, StringLength(50)]
        public string? PostalCode { get; set; }

        [Required, StringLength(100)]
        public string? City { get; set; }
    }
}
