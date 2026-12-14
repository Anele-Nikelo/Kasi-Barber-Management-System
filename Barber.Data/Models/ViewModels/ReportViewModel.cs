using Barber.Data.Models.Domains;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class ReportViewModel
    {
        public string Period { get; set; } = "Week";      // Week / Month
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public string PrevAnchor { get; set; } = "";      // yyyy-MM-dd
        public string NextAnchor { get; set; } = "";
        public string TodayAnchor { get; set; } = "";
        public string Title { get; set; } = "";

        public ReportSummary Summary { get; set; } = new();
        public List<ReportDay> Days { get; set; } = new();
        public List<ReportBarber> Barbers { get; set; } = new();
        public List<ReportService> Services { get; set; } = new();

        public decimal AverageBooking => Summary.Completed > 0 ? Summary.Collected / Summary.Completed : 0m;

        // Percentage change, or null when the previous period had nothing to compare with
        public static int? Change(decimal now, decimal before) =>
            before <= 0 ? (int?)null : (int)Math.Round((now - before) / before * 100);
    }
}
