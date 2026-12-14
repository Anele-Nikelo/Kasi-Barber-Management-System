using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class ReportBarber
    {
        public int BarberID { get; set; }
        public string BarberName { get; set; } = "";
        public int Bookings { get; set; }
        public int Completed { get; set; }
        public decimal Collected { get; set; }
        public decimal Expected { get; set; }
    }
}
