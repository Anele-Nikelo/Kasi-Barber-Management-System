using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class ClientSummary
    {
        public const int GoldThreshold = 10;

        public int ClientID { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string LoyaltyTier { get; set; } = "Standard";
        public int TotalHaircuts { get; set; }
        public int UpcomingCount { get; set; }

        public bool IsGold => TotalHaircuts >= GoldThreshold;
        public string DisplayTier => IsGold ? "Gold" : LoyaltyTier;
        public int VisitsToGold => Math.Max(0, GoldThreshold - TotalHaircuts);
    }
}
