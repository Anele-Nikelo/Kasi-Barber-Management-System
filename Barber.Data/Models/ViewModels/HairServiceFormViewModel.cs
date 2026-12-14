using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace Barber.Data.Models.ViewModels
{
    public class HairServiceFormViewModel
    {
        // Edit this list to add or rename service types.
        public static readonly string[] ServiceTypes =
            { "Low Fade", "Mid Fade", "High Fade", "Beard", "Kids", "General" };

        public int ServiceID { get; set; }

        [Required(ErrorMessage = "Enter the service name.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Service name must be 2 to 100 characters.")]
        [RegularExpression(@"^\p{L}[\p{L}\s'&\-\.\/]*$", ErrorMessage = "Service name can only contain letters, spaces and ' & - . /")]
        [Display(Name = "Service name")]
        public string ServiceName { get; set; } = "";

        [Required(ErrorMessage = "Select a service type.")]
        [Display(Name = "Service type")]
        public string ServiceType { get; set; } = "General";

        [StringLength(500, ErrorMessage = "Description must be 500 characters or less.")]
        public string? Description { get; set; }

        [Range(typeof(decimal), "1", "10000", ErrorMessage = "Price must be between R1 and R10,000.")]
        public decimal Price { get; set; }

        [Range(5, 600, ErrorMessage = "Duration must be between 5 and 600 minutes.")]
        [Display(Name = "Duration (minutes)")]
        public int DurationMinutes { get; set; } = 30;

        [Display(Name = "Show on booking page")]
        public bool IsActive { get; set; } = true;

        public string? ExistingImageFileName { get; set; }

        [Display(Name = "Image")]
        public IFormFile? ImageFile { get; set; }
    }
}
