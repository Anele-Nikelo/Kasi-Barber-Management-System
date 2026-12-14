using Barber.Data.Models.Domains;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class ViewModelBarber
    {
        public IEnumerable<BarberInfo> Barbers { get; set; } = new List<BarberInfo>();
        public int TotalRecords { get; set; }
        public int CountInactive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
    }
}
