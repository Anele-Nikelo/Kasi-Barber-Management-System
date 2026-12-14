using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class ProfileForm
    {
        [Required(ErrorMessage = "Enter your first name.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be 2 to 50 characters.")]
        [RegularExpression(@"^[\p{L}][\p{L}\s'\-]*$", ErrorMessage = "First name can only contain letters, spaces, hyphens and apostrophes.")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Enter your last name.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be 2 to 50 characters.")]
        [RegularExpression(@"^[\p{L}][\p{L}\s'\-]*$", ErrorMessage = "Last name can only contain letters, spaces, hyphens and apostrophes.")]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "Enter your phone number.")]
        [RegularExpression(@"^(\+27|27|0)[\s\-]?\d{2}[\s\-]?\d{3}[\s\-]?\d{4}$",
            ErrorMessage = "Enter a valid South African number, e.g. 071 123 4567.")]
        public string PhoneNumber { get; set; } = "";
    }
}
