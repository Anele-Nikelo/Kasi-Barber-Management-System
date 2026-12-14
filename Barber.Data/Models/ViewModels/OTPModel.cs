using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class OTPModel
    {
        [Required]
        public string UserName { get; set; } = "";

        [Required(ErrorMessage = "Enter the OTP number.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "The OTP is 6 digits.")]
        public string OTPNo { get; set; } = "";
    }
}
