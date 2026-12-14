using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.Domains
{
    public class LoginRow
    {
        public int UserID { get; set; }
        public string Email { get; set; } = "";
        public string UserRole { get; set; } = "";
    }
}
