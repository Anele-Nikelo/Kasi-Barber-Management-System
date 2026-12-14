using Barber.Data.Models.Domains;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class ViewModelService
    {
        public IEnumerable<HairService> Service { get; set; } = new List<HairService>();
        public int TotalRecords { get; set; }
        public int CountInServices { get; set; }   // active count
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 8;
        public string? Search { get; set; }

        public int TotalPages =>
            PageSize <= 0 ? 1 : (int)System.Math.Ceiling((double)TotalRecords / PageSize);
    }
}
