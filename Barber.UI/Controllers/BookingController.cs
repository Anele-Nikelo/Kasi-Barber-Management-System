using Barber.Data.Models.Domains;
using Barber.Data.Models.ViewModels;
using Barber.Data.Repositories;
using Barber.Data.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Net;
using System.Net.Mail;

namespace Barber.UI.Controllers
{
    public class BookingController : Controller
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxImageBytes = 2 * 1024 * 1024;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IBookingRepository _pm;


        public BookingController(IBookingRepository BookingRepository, IWebHostEnvironment env, IConfiguration config)
        {
            _env = env;
            _configuration = config;
            _pm = BookingRepository;

        }
        [HttpGet]
        public async Task<IActionResult> Book()
        {
            try
            {
                var services = await _pm.GetAllServices();
                return View(services.ToList());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);   // or use ILogger
                TempData["unsuccessful"] = "Could not load services.";
                return View(new List<HairServiceFormViewModel>());
            }
        }
        [HttpGet]
        public async Task<IActionResult> Service(int PageNumber = 1, int PageSize = 8)
        {
            try
            {
                var viewModel = await _pm.GetAllServiceData(PageNumber, PageSize);

                if (!viewModel.Service.Any())
                {
                    viewModel.TotalRecords = 0;
                    TempData["unsuccessful"] = "No services found.";
                }

                return View("Service", viewModel);
            }
            catch (Exception ex)
            {
                // TODO: log ex
                TempData["unsuccessful"] = "An error occurred while loading the services.";
                return View("Service", new ViewModelService());
            }
        }
        [HttpGet]
        public async Task<IActionResult> ServiceSelection(int? serviceId)
        {
            try
            {
                var services = await _pm.GetAllServices();
                var activeServices = services.Where(s => s.IsActive).ToList();

                // Pass selected ID to keep the radio button checked if they go back
                ViewData["SelectedId"] = serviceId;

                return View(activeServices);
            }
            catch (Exception)
            {
                TempData["unsuccessful"] = "Could not load services.";
                return RedirectToAction("Index", "Home");
            }
        }

        // ---------- service image helpers (separate from the barber ones) ----------

        private void ValidateServiceImage(IFormFile? file)
        {
            if (file == null || file.Length == 0) return;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                ModelState.AddModelError(nameof(HairServiceFormViewModel.ImageFile),
                    "Only .jpg, .jpeg, .png and .webp images are allowed.");

            if (file.Length > MaxImageBytes)
                ModelState.AddModelError(nameof(HairServiceFormViewModel.ImageFile),
                    "The image must be 2 MB or smaller.");
        }

        private async Task<string?> SaveServiceImageAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid():N}{ext}";
            var folder = Path.Combine(_env.WebRootPath, "images", "services");
            Directory.CreateDirectory(folder);

            using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
            await file.CopyToAsync(stream);

            return fileName;   // ImageFileName stores the file name only
        }

        private void DeleteServiceImage(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return;

            var path = Path.Combine(_env.WebRootPath, "images", "services", Path.GetFileName(fileName));
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
        }
        [HttpGet]
        public async Task<IActionResult> Barbers(string? search, int PageNumber = 1, int PageSize = 10)
        {
            try
            {
                var viewModel = await _pm.GetAllBarberData(PageNumber, PageSize, search);
                if (!viewModel.Barbers.Any())
                {
                    viewModel.TotalRecords = 0;
                    TempData["unsuccessful"] = "No barbers found.";
                }
                return View("Barbers", viewModel);
            }
            catch (Exception)
            {
                // Log the exception here
                TempData["unsuccessful"] = "An error occurred while loading barbers.";
                return View("Barbers", new ViewModelBarber());
            }
        }

        [HttpGet]
        public async Task<IActionResult> BarberSelection(int serviceId)
        {
            try
            {
                // 1. Get the selected service details
                var service = await _pm.GetServiceDetailsById(serviceId);
                if (service == null)
                {
                    TempData["unsuccessful"] = "Service not found.";
                    return RedirectToAction(nameof(Book));
                }

                // 2. Get all active barbers (assuming you have this repo method)
                var barbersData = await _pm.GetAllBarberData(1, 50);
                var activeBarbers = barbersData.Barbers.Where(b => b.IsActive).ToList();

                // 3. Pass data to the view using ViewBag (or create a dedicated ViewModel)
                ViewData["SelectedService"] = service;
                ViewData["ServiceId"] = serviceId;

                return View(activeBarbers);
            }
            catch (Exception)
            {
                TempData["unsuccessful"] = "An error occurred.";
                return RedirectToAction(nameof(Book));
            }
        }

        private const decimal DyePrice = 20.00m;   // keep the same as the Barber Selection page
        private const int MaxMonthsAhead = 3;

        [HttpGet]
        public async Task<IActionResult> DateTimeSelection(int serviceId, int barberId, bool dye = false)
        {
            var service = await _pm.GetServiceDetailsById(serviceId);
            if (service == null || !service.IsActive) return RedirectToAction("Book");

            var barberName = "Any Barber";
            if (barberId > 0)
            {
                var barber = (await GetActiveBarbersAsync()).FirstOrDefault(b => b.BarberID == barberId);
                if (barber == null) return RedirectToAction("BarberSelection", new { serviceId });
                barberName = barber.FullName;
            }

            ViewData["SelectedService"] = service;
            ViewData["ServiceId"] = serviceId;
            ViewData["BarberId"] = barberId;
            ViewData["BarberName"] = barberName;
            ViewData["Dye"] = dye;
            ViewData["DyePrice"] = DyePrice;
            ViewData["Today"] = AvailabilityCalculator.NowLocal().ToString("yyyy-MM-dd");
            ViewData["MaxMonths"] = MaxMonthsAhead;
            return View();
        }

        // Used by the calendar: how many spots are free on each day of a month
        [HttpGet]
        public async Task<IActionResult> MonthAvailability(int serviceId, int barberId, int year, int month)
        {
            if (month < 1 || month > 12 || year < 2000 || year > 2100) return BadRequest();

            var service = await _pm.GetServiceDetailsById(serviceId);
            if (service == null) return NotFound();

            var first = new DateTime(year, month, 1);
            var last = first.AddMonths(1).AddDays(-1);

            var barberIds = await GetBarberIdsAsync(barberId);
            var booked = await _pm.GetBookedSlots(first, last);

            return Json(AvailabilityCalculator.GetMonth(
                first, AvailabilityCalculator.NowLocal(), service.DurationMinutes, barberIds, booked));
        }

        // Used when a date is clicked: the time slots for that day
        [HttpGet]
        public async Task<IActionResult> DaySlots(int serviceId, int barberId, string date)
        {
            if (!DateTime.TryParseExact(date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                                        System.Globalization.DateTimeStyles.None, out var day))
                return BadRequest();

            var service = await _pm.GetServiceDetailsById(serviceId);
            if (service == null) return NotFound();

            var barberIds = await GetBarberIdsAsync(barberId);
            var booked = (await _pm.GetBookedSlots(day, day)).ToList();

            return Json(AvailabilityCalculator.GetSlots(
                day, AvailabilityCalculator.NowLocal(), service.DurationMinutes, barberIds, booked));
        }

        private async Task<List<BarberInfo>> GetActiveBarbersAsync()
        {
            var data = await _pm.GetAllBarberData(1, 200);
            return data.Barbers.Where(b => b.IsActive).ToList();
        }

        // barberId 0 = "Any Barber" = every active barber
        private async Task<List<int>> GetBarberIdsAsync(int barberId)
        {
            if (barberId > 0) return new List<int> { barberId };
            return (await GetActiveBarbersAsync()).Select(b => b.BarberID).ToList();
        }
        [HttpGet]
        public async Task<IActionResult> ClientInformation(
    int serviceId, int barberId, bool dye = false, string? date = null, string? time = null)
        {
            var model = new ClientInformationViewModel
            {
                ServiceID = serviceId,
                BarberID = barberId,
                Dye = dye,
                Date = date ?? "",
                Time = time ?? ""
            };

            var redirect = await PrepareClientInfoAsync(model);
            if (redirect != null) return redirect;

            return View(model);
        }
        // Step 1 -> Next: validate only, then show the review page (nothing is saved yet)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ClientInformation(ClientInformationViewModel model)
        {
            model.FirstName = (model.FirstName ?? "").Trim();
            model.LastName = (model.LastName ?? "").Trim();
            model.PhoneNumber = (model.PhoneNumber ?? "").Replace(" ", "").Trim();
            model.Email = (model.Email ?? "").Trim();
            ModelState.Clear();
            TryValidateModel(model);

            var redirect = await PrepareClientInfoAsync(model);
            if (redirect != null) return redirect;

            var phone = NormalizePhone(model.PhoneNumber);
            if (phone == null)
                ModelState.AddModelError(nameof(model.PhoneNumber),
                    "Enter a valid South African phone number, e.g. 071 123 4567.");

            if (!ModelState.IsValid)
                return View("ClientInformation", model);

            ViewData["PhoneDisplay"] = phone;
            return View("ReviewBooking", model);
        }

        // Back button on the review page: show the form again with the details filled in
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDetails(ClientInformationViewModel model)
        {
            var redirect = await PrepareClientInfoAsync(model);
            if (redirect != null) return redirect;

            ModelState.Clear();
            return View("ClientInformation", model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmBooking(ClientInformationViewModel model)
        {
            var redirect = await PrepareClientInfoAsync(model);
            if (redirect != null) return redirect;

            var phone = NormalizePhone(model.PhoneNumber);
            if (phone == null)
                ModelState.AddModelError(nameof(model.PhoneNumber),
                    "Enter a valid South African phone number, e.g. 071 123 4567.");

            // Something is wrong with the details: send them back to the form to fix it
            if (!ModelState.IsValid) return View("ClientInformation", model);

            ViewData["PhoneDisplay"] = phone;
            TryParseSlot(model.Date, model.Time, out var day, out var start);

            try
            {
                var result = await _pm.CreateBooking(new BookingCreateRequest
                {
                    FirstName = model.FirstName.Trim(),
                    LastName = model.LastName.Trim(),
                    PhoneNumber = phone!,
                    Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
                    MarketingOptIn = model.MarketingOptIn,
                    ServiceID = model.ServiceID,
                    BarberID = model.BarberID,
                    AppointmentDate = day,
                    AppointmentTime = start,
                    IsDyeAdded = model.Dye,
                    DyePrice = DyePrice,
                    BookingNotes = string.IsNullOrWhiteSpace(model.Comments) ? null : model.Comments.Trim()
                });

                if (result.Code == 1 && result.BookingRef.HasValue)
                {
                    var emailSent = false;
                    try
                    {
                        var bookingEmail = await _pm.GetBookingEmail(result.BookingRef.Value);
                        if (bookingEmail != null) emailSent = SendBookingEmail(bookingEmail, false);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine(ex);   // email problem only; the booking is already saved
                    }

                    TempData["EmailSent"] = emailSent;
                    return RedirectToAction(nameof(Success), new { reference = result.BookingRef.Value });
                }

                ModelState.AddModelError("", result.Code switch
                {
                    -1 => "Sorry, that time was just taken. Please go back and choose another time.",
                    -2 => "This service is no longer available.",
                    -3 => "That date or time is no longer valid. Please go back and choose another.",
                    -4 => "The selected barber is not available. Please go back and choose another.",
                    _ => "We could not save your booking. Please try again."
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);   // or ILogger
                ModelState.AddModelError("", "Something went wrong while saving your booking. Please try again.");
            }

            // Only reached when saving failed: show the review page again with the error
            return View("ReviewBooking", model);
        }
        // statusChanged = false -> "booking confirmed" email, true -> "status changed" email
        private bool SendBookingEmail(BookingEmail booking, bool statusChanged)
        {
            if (booking == null || string.IsNullOrWhiteSpace(booking.ClientEmail)) return false;

            var smtpClient = new SmtpClient(_configuration["SmtpSettings:Host"])
            {
                Port = int.Parse(_configuration["SmtpSettings:Port"]),
                Credentials = new NetworkCredential(_configuration["SmtpSettings:UserName"], _configuration["SmtpSettings:Password"]),
                EnableSsl = bool.Parse(_configuration["SmtpSettings:EnableSsl"])
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_configuration["SmtpSettings:UserName"], "Kasi Barber"),
                Subject = statusChanged
                    ? $"Booking {booking.Status} - {booking.Reference}"
                    : $"Booking Confirmed - {booking.Reference}",
                IsBodyHtml = true,
            };

            mailMessage.To.Add(booking.ClientEmail);

            var start = booking.AppointmentTime;
            var end = start.Add(TimeSpan.FromMinutes(booking.DurationMinutes));
            var dateTime = $"{booking.AppointmentDate:MMM d, yyyy}, {start:hh\\:mm} - {end:hh\\:mm}";
            var service = booking.ServiceName + (booking.IsDyeAdded ? " + Dye" : "");

            var intro = statusChanged
                ? $"The status of your <strong>{service}</strong> with <strong>{booking.BarberName}</strong> has been changed to <strong>{booking.Status}</strong>."
                : $"Your booking for <strong>{service}</strong> with <strong>{booking.BarberName}</strong> has been confirmed.";

            string emailBody = $@"
            <body>
                <p>Hi <strong>{WebUtility.HtmlEncode(booking.ClientName)}</strong>,</p>
                <p>{intro}</p>
                <p><strong>Appointment Details:</strong></p>
                <table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse; width: 60%;'>
                    <tr><td>Reference</td><td>{booking.Reference}</td></tr>
                    <tr><td>Agent</td><td>{WebUtility.HtmlEncode(booking.BarberName)}</td></tr>
                    <tr><td>Service</td><td>{WebUtility.HtmlEncode(service)}</td></tr>
                    <tr><td>Date, Time</td><td>{dateTime}</td></tr>
                    <tr><td>Total</td><td>R{booking.TotalPrice:0.00}</td></tr>
                </table>
                <br>
                <p>Please arrive 5 minutes before your appointment.</p>
                <p>Best regards,<br>Kasi Barber</p>
            </body>";

            mailMessage.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(emailBody, null, "text/html"));

            try
            {
                smtpClient.Send(mailMessage);
                return true;
            }
            catch (SmtpException)
            {
                return false;
            }
        }
        // Final step: the booking is saved (this was the old "Confirmation" action)
        [HttpGet]
        public async Task<IActionResult> Success(Guid reference)
        {
            if (reference == Guid.Empty) return NotFound();

            var booking = await _pm.GetBookingConfirmation(reference);
            if (booking == null) return NotFound();

            return View(booking);
        }

        // ---------- helpers ----------

        // Fills the summary fields. Returns a redirect if something in the URL is not valid.
        private async Task<IActionResult?> PrepareClientInfoAsync(ClientInformationViewModel model)
        {
            var service = await _pm.GetServiceDetailsById(model.ServiceID);
            if (service == null || !service.IsActive) return RedirectToAction("Book");

            if (!TryParseSlot(model.Date, model.Time, out var day, out _))
                return RedirectToAction("DateTimeSelection",
                    new { serviceId = model.ServiceID, barberId = model.BarberID, dye = model.Dye });

            var barberName = "Any Barber";
            if (model.BarberID > 0)
            {
                var barber = (await GetActiveBarbersAsync()).FirstOrDefault(b => b.BarberID == model.BarberID);
                if (barber == null)
                    return RedirectToAction("BarberSelection", new { serviceId = model.ServiceID });
                barberName = barber.FullName;
            }

            model.ServiceName = service.ServiceName;
            model.DurationMinutes = service.DurationMinutes;
            model.ServicePrice = service.Price;
            model.DyePrice = DyePrice;
            model.BarberName = barberName;
            model.DisplayDate = day.ToString("MMM d, yyyy", CultureInfo.InvariantCulture) + ", " + model.Time;

            return null;
        }

        private static bool TryParseSlot(string? date, string? time, out DateTime day, out TimeSpan start)
        {
            start = default;
            return DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                       DateTimeStyles.None, out day)
                && TimeSpan.TryParseExact(time, @"hh\:mm", CultureInfo.InvariantCulture, out start);
        }

        // 071 123 4567, 0711234567, +27 71 123 4567  ->  +27711234567
        private static string? NormalizePhone(string? input)
        {
            var digits = new string((input ?? "").Where(char.IsDigit).ToArray());

            if (digits.StartsWith("27")) digits = digits.Substring(2);
            else if (digits.StartsWith("0")) digits = digits.Substring(1);

            return digits.Length == 9 ? "+27" + digits : null;
        }
        public IActionResult Confirmation()
        {
            return View();
        }
        public IActionResult Success()
        {
            return View();
        }
    }
}
