using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class AddMemberFormModel
    {
        public int Id { get; set; }
        [StringLength(50, ErrorMessage = "First Name cannot be longer than 50 characters.")]
        [Display(Name = "First Name")]
        [Required]
        public string FirstName { get; set; } = string.Empty;


        [StringLength(50, ErrorMessage = "Last Name cannot be longer than 50 characters.")]
        [Display(Name = "Last Name")]
        [Required]
        public string LastName { get; set; } = string.Empty;

        [EmailAddress]
        [Display(Name = "Email")]
        [Required]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "Phone")]
        public string? Phone { get; set; }

        [StringLength(100, ErrorMessage = "Job Title cannot be longer than 100 characters.")]
        [Display(Name = "Job Title")]
        public string JobTitle { get; set; } = string.Empty;


        [Display(Name = "Address")]
        [Required]
        public MemberAddressModel Address { get; set; } = new MemberAddressModel();

        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [Range(1, 31, ErrorMessage = "Day must be between 1 and 31.")]
        [Display(Name = "Day")]
        public int? BirthDay { get; set; }

        [Range(1, 12, ErrorMessage = "Month must be between 1 and 12.")]
        [Display(Name = "Month")]
        public int? BirthMonth { get; set; }

        [Range(1900, 2100, ErrorMessage = "Year must be valid.")]
        [Display(Name = "Year")]
        public int? BirthYear { get; set; }

        public string? ProfileImage { get; set; }

        public void SetDateOfBirth()
        {
            if (BirthDay.HasValue && BirthMonth.HasValue && BirthYear.HasValue)
            {
                try
                {
                    DateOfBirth = new DateTime(BirthYear.Value, BirthMonth.Value, BirthDay.Value);
                }
                catch (ArgumentOutOfRangeException)
                {
                    DateOfBirth = null;
                }
            }
            else
            {
                DateOfBirth = null;
            }
        }

        public void SetBirthFields()
        {
            if (DateOfBirth.HasValue)
            {
                BirthDay = DateOfBirth.Value.Day;
                BirthMonth = DateOfBirth.Value.Month;
                BirthYear = DateOfBirth.Value.Year;
            }
        }
    }
}
    public class MemberAddressModel
    {
        [StringLength(250, ErrorMessage = "Street Name cannot be longer than 250 characters.")]
        [Display(Name = "Street Name")]
        [Required]
        public string? StreetName { get; set; }

        [StringLength(50, ErrorMessage = "Postal Code cannot be longer than 50 characters.")]
        [Display(Name = "Postal Code")]
        public string? PostalCode { get; set; }

        [StringLength(100, ErrorMessage = "City cannot be longer than 100 characters.")]
        [Display(Name = "City")]
        public string? City { get; set; }
    }
