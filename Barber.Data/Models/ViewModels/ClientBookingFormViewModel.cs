using Barber.Data.Models.Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Barber.Data.Models.ViewModels
{
    public class ClientBookingFormViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Select a service.")]
        [Display(Name = "Service")]
        public int ServiceID { get; set; }

        [Display(Name = "Preferred Barber")]
        public int BarberID { get; set; }                 // 0 = any barber

        [Required(ErrorMessage = "Choose a date.")]
        public string Date { get; set; } = "";            // yyyy-MM-dd

        [Required(ErrorMessage = "Choose a time.")]
        public string Time { get; set; } = "";            // HH:mm

        [Display(Name = "Add hair dye")]
        public bool Dye { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        // Display only (filled by the controller, never posted back)
        public string? ClientName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public List<HairServiceFormViewModel> Services { get; set; } = new();
        public List<BarberInfo> Barbers { get; set; } = new();
        public decimal DyePrice { get; set; }
        public string? TodayIso { get; set; }
    }
}
