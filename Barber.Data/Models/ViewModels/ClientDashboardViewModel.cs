using Barber.Data.Models.Domains;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class ClientDashboardViewModel
    {
        public ClientSummary Summary { get; set; } = new();
        public List<ClientAppointment> Upcoming { get; set; } = new();
        public bool HasProfile { get; set; }
    }
}
