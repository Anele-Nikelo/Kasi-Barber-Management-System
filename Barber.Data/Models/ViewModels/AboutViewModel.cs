using Barber.Data.Models.Domains;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class AboutViewModel
    {
        public List<AboutBarber> Barbers { get; set; } = new();
    }
}
