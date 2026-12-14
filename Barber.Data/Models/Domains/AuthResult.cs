using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class AuthResult
    {
        public int UserID { get; set; }
        public string Role { get; set; } = "";
        public int IsValid { get; set; }          // 1 = success
    }
}
