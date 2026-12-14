using Barber.Data.Models.Domains;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class DashboardViewModel
    {
        public DateTime Today { get; set; }
        public DashboardSummary Summary { get; set; } = new();
        public List<DashboardDay> Week { get; set; } = new();
        public List<UpcomingAppointment> Upcoming { get; set; } = new();

        // Percentage change, or null when last week had nothing to compare with
        public static int? Change(decimal now, decimal before) =>
            before <= 0 ? (int?)null : (int)Math.Round((now - before) / before * 100);
    }
}
