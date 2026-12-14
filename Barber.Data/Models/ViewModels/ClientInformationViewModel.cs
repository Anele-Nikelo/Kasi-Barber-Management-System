using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class ClientInformationViewModel
    {
        // Carried through the steps
        public int ServiceID { get; set; }
        public int BarberID { get; set; }                 // 0 = any barber
        public bool Dye { get; set; }

        [Required] public string Date { get; set; } = ""; // yyyy-MM-dd
        [Required] public string Time { get; set; } = ""; // HH:mm

        // Form fields
        [Required(ErrorMessage = "Enter your first name.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be 2 to 50 characters.")]
        [RegularExpression(@"^\p{L}+$", ErrorMessage = "First name can only contain letters.")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Enter your last name.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be 2 to 50 characters.")]
        [RegularExpression(@"^\p{L}+$", ErrorMessage = "Last name can only contain letters.")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "Enter your phone number.")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "The phone number must be exactly 10 digits, starting with 0 (e.g. 0711234567).")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = "";

        [Required(ErrorMessage = "Enter your email address so we can send your confirmation.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$", ErrorMessage = "Enter a valid email address, e.g. name@example.com.")]
        [StringLength(100, ErrorMessage = "Email must be 100 characters or less.")]
        [Display(Name = "Email Address")]
        public string? Email { get; set; }

        [StringLength(500, ErrorMessage = "Comments must be 500 characters or less.")]
        public string? Comments { get; set; }

        public bool MarketingOptIn { get; set; }

        // Display only (filled by the controller, never posted back)
        public string? ServiceName { get; set; }
        public int DurationMinutes { get; set; }
        public decimal ServicePrice { get; set; }
        public decimal DyePrice { get; set; }
        public string? BarberName { get; set; }
        public string? DisplayDate { get; set; }

        public decimal Total => ServicePrice + (Dye ? DyePrice : 0m);
    }
}