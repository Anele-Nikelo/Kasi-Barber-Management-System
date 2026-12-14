using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class ClientAppointment
    {
        public int BookingID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public string ServiceName { get; set; } = "";
        public int DurationMinutes { get; set; }
        public bool IsDyeAdded { get; set; }
        public string BarberName { get; set; } = "";
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "";
    }
}
