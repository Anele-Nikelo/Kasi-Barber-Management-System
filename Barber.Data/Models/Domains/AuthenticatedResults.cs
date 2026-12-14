using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class AuthenticatedResults
    {
        public int Success { get; set; }
        public string Role { get; set; } = "";
        public int UserID { get; set; }
    }
}
