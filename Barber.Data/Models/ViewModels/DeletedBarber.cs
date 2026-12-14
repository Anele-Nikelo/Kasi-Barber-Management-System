using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class DeletedBarber
    {
        public int BarberID { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string? Nickname { get; set; }
        public string Role { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string? Email { get; set; }
        public string? ProfileImageUrl { get; set; }
        public DateTime? DeletedAt { get; set; }

        public string FullName => $"{FirstName} {LastName}".Trim();
    }

}
