using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class AboutBarber
    {
        public int BarberID { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string? Nickname { get; set; }
        public string Role { get; set; } = "";
        public string? ProfileImageUrl { get; set; }

        public string FullName => $"{FirstName} {LastName}".Trim();
        public string DisplayName => string.IsNullOrWhiteSpace(Nickname) ? FirstName : Nickname!;
    }
}
