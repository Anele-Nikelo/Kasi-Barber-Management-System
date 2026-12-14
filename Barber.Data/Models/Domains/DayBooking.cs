using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class DayBooking
    {
        public int BookingID { get; set; }
        public int BarberID { get; set; }
        public string BarberName { get; set; } = "";
        public string ClientName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string ServiceName { get; set; } = "";
        public int DurationMinutes { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public bool IsDyeAdded { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "";
        public string? BookingNotes { get; set; }

        public int StartMinutes => (int)AppointmentTime.TotalMinutes;
        public TimeSpan EndTime => AppointmentTime.Add(TimeSpan.FromMinutes(DurationMinutes));
        public string StatusKey => (Status ?? "").ToLowerInvariant();
        public bool IsBooked => string.Equals(Status, "Booked", StringComparison.OrdinalIgnoreCase);
        public bool IsCompleted => string.Equals(Status, "Completed", StringComparison.OrdinalIgnoreCase);
        public bool IsCancelled => string.Equals(Status, "Cancelled", StringComparison.OrdinalIgnoreCase);
    }
}

