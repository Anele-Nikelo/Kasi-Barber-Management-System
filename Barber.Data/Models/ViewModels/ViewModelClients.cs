using Barber.Data.Models.Domains;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class ViewModelClients
    {
        public IEnumerable<ClientRow> Clients { get; set; } = new List<ClientRow>();
        public int TotalRecords { get; set; }
        public ClientCounts Counts { get; set; } = new();
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
        public string Status { get; set; } = "All";
        public string Type { get; set; } = "All";

        public int TotalPages => PageSize <= 0 ? 1 : (int)Math.Ceiling((double)TotalRecords / PageSize);
    }
}
