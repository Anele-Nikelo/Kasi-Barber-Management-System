using Barber.Data.Models.Domains;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class ViewModelClientHistory
    {
        public IEnumerable<ClientBookingRow> Bookings { get; set; } = new List<ClientBookingRow>();
        public ClientHistorySummary Summary { get; set; } = new();
        public int TotalRecords { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Status { get; set; } = "All";
        public string? Search { get; set; }

        public int TotalPages => PageSize <= 0 ? 1 : (int)Math.Ceiling((double)TotalRecords / PageSize);
    }
}
