using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class WelcomeEmail
    {
        public int UserID { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
    }
}
