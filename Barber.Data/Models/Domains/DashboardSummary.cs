using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class DashboardSummary
    {
        public DateTime WeekStart { get; set; }
        public decimal WeeklyRevenue { get; set; }
        public decimal ExpectedRevenue { get; set; }
        public decimal LastWeekRevenue { get; set; }
        public int WeeklyBookings { get; set; }
        public int WeeklyCompleted { get; set; }
        public int LastWeekBookings { get; set; }
        public int UpcomingCount { get; set; }
        public int UpcomingToday { get; set; }
        public TimeSpan? NextTodayTime { get; set; }
        public int ActiveBarbers { get; set; }
        public int BarbersBookedToday { get; set; }
    }
}
