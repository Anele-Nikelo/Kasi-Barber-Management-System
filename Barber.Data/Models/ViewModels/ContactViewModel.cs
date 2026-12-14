using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class ContactViewModel
    {
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Enter your name.")]
        [System.ComponentModel.DataAnnotations.StringLength(60, MinimumLength = 2, ErrorMessage = "Name must be 2 to 60 characters.")]
        [System.ComponentModel.DataAnnotations.RegularExpression(@"^\p{L}[\p{L}\s'\-]*$", ErrorMessage = "Name can only contain letters, spaces, hyphens and apostrophes.")]
        public string Name { get; set; } = "";

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Enter your email address.")]
        [System.ComponentModel.DataAnnotations.RegularExpression(@"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$", ErrorMessage = "Enter a valid email address.")]
        [System.ComponentModel.DataAnnotations.StringLength(100)]
        public string Email { get; set; } = "";

        [System.ComponentModel.DataAnnotations.RegularExpression(@"^0\d{9}$", ErrorMessage = "The phone number must be 10 digits, starting with 0.")]
        public string? Phone { get; set; }

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Enter a message.")]
        [System.ComponentModel.DataAnnotations.StringLength(1000, MinimumLength = 10, ErrorMessage = "Message must be 10 to 1000 characters.")]
        public string Message { get; set; } = "";
    }
}
