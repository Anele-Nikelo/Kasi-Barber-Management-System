using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class DeletedService
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = "";
        public string ServiceType { get; set; } = "";
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
        public string? ImageFileName { get; set; }
        public DateTime? DeletedAt { get; set; }
    }

}
