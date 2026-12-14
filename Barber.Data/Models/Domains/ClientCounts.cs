using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class ClientCounts
    {
        public int RegisteredCount { get; set; }
        public int GuestCount { get; set; }
        public int InactiveCount { get; set; }
    }
}
