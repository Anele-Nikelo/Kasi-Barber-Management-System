using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class BookingConfirmation
    {
        public int BookingID { get; set; }
        public Guid BookingRef { get; set; }
        public string Status { get; set; } = "";
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public bool IsDyeAdded { get; set; }
        public decimal TotalPrice { get; set; }
        public string? BookingNotes { get; set; }
        public string ServiceName { get; set; } = "";
        public decimal ServicePrice { get; set; }
        public int DurationMinutes { get; set; }
        public string BarberName { get; set; } = "";
        public string ClientName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string? Email { get; set; }

        public string Reference => "KB-" + BookingID.ToString("D5");
        public decimal DyeAmount => IsDyeAdded ? Math.Max(0m, TotalPrice - ServicePrice) : 0m;
    }
}
