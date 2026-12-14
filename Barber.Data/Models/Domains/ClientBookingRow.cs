using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class ClientBookingRow
    {
        public int BookingID { get; set; }
        public int ServiceID { get; set; }
        public int BarberID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public string ServiceName { get; set; } = "";
        public int DurationMinutes { get; set; }
        public bool IsDyeAdded { get; set; }
        public string BarberName { get; set; } = "";
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "";
        public bool CanCancel { get; set; }
        public string DisplayStatus { get; set; } = "";   // Confirmed / Completed / Cancelled / Past
    }
}
