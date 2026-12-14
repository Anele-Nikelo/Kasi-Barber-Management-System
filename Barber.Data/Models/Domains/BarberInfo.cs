using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class BarberInfo
    {
        public int BarberID { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string? Email { get; set; }
        public string Role { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public string? ProfileImageUrl { get; set; }
        public int? UserID { get; set; }
        public string? Nickname { get; set; }

        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
