using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class ClientRow
    {
        public int? ClientID { get; set; }      
        public int? UserID { get; set; }        
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string? Email { get; set; }
        public string LoyaltyTier { get; set; } = "Standard";
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool HasAccount { get; set; }
        public int BookingCount { get; set; }
        public DateTime? LastVisit { get; set; }

        public bool HasProfile => ClientID.HasValue;
        public string FullName => HasProfile && !string.IsNullOrWhiteSpace(FirstName)
            ? $"{FirstName} {LastName}".Trim()
            : (Email ?? "Unknown");
    }
}
