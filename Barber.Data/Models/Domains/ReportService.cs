using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class ReportService
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = "";
        public int Bookings { get; set; }
        public int Completed { get; set; }
        public decimal Collected { get; set; }
        public decimal Expected { get; set; }
    }
}
