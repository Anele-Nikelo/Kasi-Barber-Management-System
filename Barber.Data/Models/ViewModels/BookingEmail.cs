using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class BookingEmail
    {
        public int BookingID { get; set; }
        public string Reference { get; set; } = "";       // e.g. KB-00042
        public string ClientName { get; set; } = "";
        public string ClientEmail { get; set; } = "";
        public string ServiceName { get; set; } = "";
        public string BarberName { get; set; } = "";
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public int DurationMinutes { get; set; }
        public bool IsDyeAdded { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "";
    }
}
