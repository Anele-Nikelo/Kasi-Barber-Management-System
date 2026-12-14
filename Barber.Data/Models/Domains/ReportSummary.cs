using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class ReportSummary
    {
        public decimal Collected { get; set; }
        public decimal Expected { get; set; }
        public int Bookings { get; set; }
        public int Completed { get; set; }
        public int Cancelled { get; set; }
        public int DyeCount { get; set; }
        public int NewClients { get; set; }
        public decimal PrevCollected { get; set; }
        public int PrevBookings { get; set; }
        public int PrevCancelled { get; set; }
    }
}
