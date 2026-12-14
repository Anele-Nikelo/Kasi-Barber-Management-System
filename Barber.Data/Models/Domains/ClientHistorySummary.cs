using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class ClientHistorySummary
    {
        public int TotalVisits { get; set; }
        public decimal TotalSpent { get; set; }
        public int CancelledCount { get; set; }
        public string? FavouriteBarber { get; set; }
        public string? FavouriteService { get; set; }
    }
}
