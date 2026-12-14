using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class ForgotPassword
    {
        [Required(ErrorMessage = "Enter your username (email address).")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string UserName { get; set; } = "";
    }
}
