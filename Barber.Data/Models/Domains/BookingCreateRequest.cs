using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class BookingCreateRequest
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string? Email { get; set; }
        public bool MarketingOptIn { get; set; }
        public int ServiceID { get; set; }
        public int BarberID { get; set; }                 // 0 = any barber
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public bool IsDyeAdded { get; set; }
        public decimal DyePrice { get; set; }
        public string? BookingNotes { get; set; }
    }
}
