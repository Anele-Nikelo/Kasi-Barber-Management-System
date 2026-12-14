using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class BarberFormViewModel
    {
        public static readonly string[] Roles =
            { "Master Barber", "Senior Barber", "Barber", "Junior Barber", "Receptionist" };

        public int BarberID { get; set; }

        [Required(ErrorMessage = "Enter the first name.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be 2 to 50 characters.")]
        [RegularExpression(@"^\p{L}+$", ErrorMessage = "First name can only contain letters.")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Enter the last name.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be 2 to 50 characters.")]
        [RegularExpression(@"^\p{L}+$", ErrorMessage = "Last name can only contain letters.")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = "";

        [StringLength(50, MinimumLength = 2, ErrorMessage = "Nickname must be 2 to 50 characters.")]
        [RegularExpression(@"^\p{L}[\p{L}\s'\-]*$", ErrorMessage = "Nickname can only contain letters, spaces, hyphens and apostrophes.")]
        public string? Nickname { get; set; }

        [Required(ErrorMessage = "Enter the phone number.")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "The phone number must be exactly 10 digits, starting with 0 (e.g. 0821234567).")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = "";

        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$", ErrorMessage = "Enter a valid email address, e.g. name@example.com.")]
        [StringLength(100, ErrorMessage = "Email must be 100 characters or less.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Select a role.")]
        [Display(Name = "Role / Title")]
        public string Role { get; set; } = "";

        public bool IsActive { get; set; } = true;

        [Display(Name = "Photo")]
        public IFormFile? ProfileImage { get; set; }
        public string? ExistingImageUrl { get; set; }
    }
}
