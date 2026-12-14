using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class OtpVerified
    {
        public bool IsValid { get; set; }
        public Guid? Token { get; set; }
    }
}
