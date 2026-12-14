using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public static class BusinessInfo
    {
        public const string Name = "Kasi Barber";
        public const string Street = "77 Jijana St";
        public const string Area = "Wells State";
        public const string City = "Gqeberha, 7001";
        public const string Phone = "078 455 4525";
        public const string PhoneLink = "+27110000000";
        public const string WhatsAppLink = "27710000000";
        public const string Email = "info@kasibarber.co.za";

        public static string FullAddress => $"{Street}, {Area}, {City}";

        public static readonly (string Day, string Time)[] Hours =
        {
            ("Monday - Friday", "08:00 - 18:00"),
            ("Saturday", "08:00 - 16:00"),
            ("Sunday", "Closed")
        };
        public const string Facebook = "https://www.facebook.com/KasiBarber";
        public const string Instagram = "https://www.instagram.com/KasiBarber";
        public const string YouTube = "https://www.youtube.com/@KasiBarber";
        public static string WhatsApp => string.IsNullOrWhiteSpace(WhatsAppLink) ? "" : $"https://wa.me/{WhatsAppLink}";

    }
}
