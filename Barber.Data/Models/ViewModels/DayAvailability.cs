using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class DayAvailability
    {
        public string Date { get; set; } = "";   // yyyy-MM-dd
        public int Available { get; set; }
        public int Total { get; set; }
        public bool Closed { get; set; }
    }

}
