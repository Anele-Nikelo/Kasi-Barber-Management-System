using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class DashboardDay
    {
        public DateTime DayDate { get; set; }
        public int Bookings { get; set; }
        public decimal Revenue { get; set; }
        public decimal Expected { get; set; }
    }
}
