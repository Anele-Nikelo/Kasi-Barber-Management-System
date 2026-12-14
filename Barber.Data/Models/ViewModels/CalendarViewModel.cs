using Barber.Data.Models.Domains;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class CalendarViewModel
    {
        public DateTime Date { get; set; }
        public DateTime Today { get; set; }
        public List<DayBooking> Bookings { get; set; } = new();
        public List<BarberInfo> Barbers { get; set; } = new();
    }
}
