using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class HairService
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = "";
        public string ServiceType { get; set; } = "General";
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; } = 30;
        public bool IsActive { get; set; } = true;
        public string? ImageFileName { get; set; }

        // Convenience for views
        public string ImageUrl =>
            string.IsNullOrWhiteSpace(ImageFileName)
                ? "/images/services/default.jpg"
                : "/images/services/" + ImageFileName;
    }
}
