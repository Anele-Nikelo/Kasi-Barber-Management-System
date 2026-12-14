using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class OtpGenerated
    {
        public bool IsValid { get; set; }
        public string? OTPNo { get; set; }
    }
}
