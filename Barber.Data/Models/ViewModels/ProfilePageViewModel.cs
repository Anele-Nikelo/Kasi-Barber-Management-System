using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class ProfilePageViewModel
    {
        public ProfileForm Profile { get; set; } = new();
        public PasswordForm Password { get; set; } = new();
        public string? Email { get; set; }     // display only

        public string Initial =>
            string.IsNullOrWhiteSpace(Profile.FirstName) ? "C" : Profile.FirstName.Substring(0, 1).ToUpper();
    }
}
