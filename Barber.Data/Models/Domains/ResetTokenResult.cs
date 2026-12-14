using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class ResetTokenResult
    {
        public Guid Token { get; set; }
        public string Email { get; set; } = "";
    }
}
