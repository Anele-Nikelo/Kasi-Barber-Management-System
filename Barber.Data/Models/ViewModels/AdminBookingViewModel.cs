using Barber.Data.Models.Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class AdminBookingViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Select a service.")]
        [Display(Name = "Service")]
        public int ServiceID { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Select a valid barber.")]
        [Display(Name = "Barber")]
        public int BarberID { get; set; }                 // 0 = any barber

        [Required(ErrorMessage = "Choose a date.")]
        [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "Choose a valid date.")]
        public string Date { get; set; } = "";            // yyyy-MM-dd

        [Required(ErrorMessage = "Choose a time.")]
        [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "Choose a valid time.")]
        public string Time { get; set; } = "";            // HH:mm

        [Display(Name = "Add hair dye")]
        public bool Dye { get; set; }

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

        [Required(ErrorMessage = "Enter the phone number.")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "The phone number must be exactly 10 digits, starting with 0 (e.g. 0711234567).")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = "";

        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$", ErrorMessage = "Enter a valid email address, e.g. name@example.com.")]
        [StringLength(100, ErrorMessage = "Email must be 100 characters or less.")]
        public string? Email { get; set; }

        [StringLength(500, ErrorMessage = "Notes must be 500 characters or less.")]
        public string? Notes { get; set; }

        // Display only (filled by the controller)
        public List<HairService> Services { get; set; } = new();
        public List<BarberInfo> Barbers { get; set; } = new();
        public decimal DyePrice { get; set; }
        public string TodayIso { get; set; } = "";
    }
}
