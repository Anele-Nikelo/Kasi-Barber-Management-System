using Barber.Data.Models.Domains;
using Barber.Data.Models.ViewModels;
using Barber.Data.Repositories;
using Barber.Data.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Barber.UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxImageBytes = 2 * 1024 * 1024;
        private const decimal DyePrice = 20.00m;   
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IBookingRepository _pm;
        private readonly IAdminRepository _barbers;


        public AdminController(IBookingRepository BookingRepository, IAdminRepository barbers, IWebHostEnvironment env, IConfiguration config)
        {
            _env = env;
            _configuration = config;
            _pm = BookingRepository;
            _barbers = barbers;
        }
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            try
            {
                var now = AvailabilityCalculator.NowLocal();
                var viewModel = await _pm.GetDashboard(now);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);   // or ILogger
                TempData["unsuccessful"] = "An error occurred while loading the dashboard.";
                return View(new DashboardViewModel { Today = DateTime.Today });
            }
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
        public IActionResult AddBarber()
        {
            return View(new BarberFormViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBarber(BarberFormViewModel model)
        {
            if (!BarberFormViewModel.Roles.Contains(model.Role) && !string.IsNullOrWhiteSpace(model.Role))
            {
                // Allow an older saved role only when editing and it is unchanged
                var unchanged = model.BarberID > 0 && (await _barbers.GetBarberById(model.BarberID))?.Role == model.Role;
                if (!unchanged) ModelState.AddModelError(nameof(model.Role), "Select a role from the list.");
            }

            ValidateImage(model.ProfileImage);
            if (!ModelState.IsValid) return View(model);

            try
            {
                var barber = new BarberInfo
                {
                    FirstName = model.FirstName.Trim(),
                    LastName = model.LastName.Trim(),
                    Nickname = string.IsNullOrWhiteSpace(model.Nickname) ? null : model.Nickname.Trim(),
                    PhoneNumber = model.PhoneNumber.Trim(),
                    Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
                    Role = model.Role,
                    IsActive = model.IsActive,
                    ProfileImageUrl = await SaveImageAsync(model.ProfileImage)
                };

                var newId = await _pm.AddBarber(barber);

                if (newId == -1)
                {
                    DeleteImage(barber.ProfileImageUrl);
                    ModelState.AddModelError(nameof(model.PhoneNumber),
                        "A barber with this phone number already exists.");
                    return View(model);
                }

                TempData["successful"] = $"{barber.FullName} was added.";
                return RedirectToAction(nameof(Barbers));
            }
            catch (Exception)
            {
                // Log the exception here
                ModelState.AddModelError("", "Something went wrong while saving. Please try again.");
                return View(model);
            }
        }

        // ---------- helpers ----------

        private void ValidateImage(IFormFile? file)
        {
            if (file == null || file.Length == 0) return;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                ModelState.AddModelError(nameof(BarberFormViewModel.ProfileImage),
                    "Only .jpg, .jpeg, .png and .webp images are allowed.");

            if (file.Length > MaxImageBytes)
                ModelState.AddModelError(nameof(BarberFormViewModel.ProfileImage),
                    "The image must be 2 MB or smaller.");
        }

        private async Task<string?> SaveImageAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid():N}{ext}";
            var folder = Path.Combine(_env.WebRootPath, "images", "barbers");
            Directory.CreateDirectory(folder);

            using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
            await file.CopyToAsync(stream);

            return "/images/barbers/" + fileName;   // stored in ProfileImageUrl
        }

        private void DeleteImage(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;

            var path = Path.Combine(_env.WebRootPath, url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
        }
        [HttpGet]
        public async Task<IActionResult> EditBarber(int id)
        {
            var b = await _barbers.GetBarberById(id);
            if (b == null) return NotFound();

            return View(new BarberFormViewModel
            {
                BarberID = b.BarberID,
                FirstName = b.FirstName,
                LastName = b.LastName,
                Nickname = b.Nickname,
                PhoneNumber = b.PhoneNumber,
                Email = b.Email,
                Role = b.Role,
                IsActive = b.IsActive,
                ExistingImageUrl = b.ProfileImageUrl
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBarber(int id, BarberFormViewModel model)
        {
            if (id != model.BarberID) return BadRequest();

            var existing = await _barbers.GetBarberById(id);
            if (existing == null) return NotFound();

            if (!BarberFormViewModel.Roles.Contains(model.Role) && !string.IsNullOrWhiteSpace(model.Role))
            {
                // Allow an older saved role only when editing and it is unchanged
                var unchanged = model.BarberID > 0 && (await _barbers.GetBarberById(model.BarberID))?.Role == model.Role;
                if (!unchanged) ModelState.AddModelError(nameof(model.Role), "Select a role from the list.");
            }

            ValidateImage(model.ProfileImage);
            if (!ModelState.IsValid)
            {
                model.ExistingImageUrl = existing.ProfileImageUrl;
                return View(model);
            }

            string? newUrl = null;
            try
            {
                var oldUrl = existing.ProfileImageUrl;

                existing.FirstName = model.FirstName.Trim();
                existing.LastName = model.LastName.Trim();
                existing.Nickname = string.IsNullOrWhiteSpace(model.Nickname) ? null : model.Nickname.Trim();
                existing.PhoneNumber = model.PhoneNumber.Trim();
                existing.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
                existing.Role = model.Role;
                existing.IsActive = model.IsActive;

                if (model.ProfileImage != null && model.ProfileImage.Length > 0)
                {
                    newUrl = await SaveImageAsync(model.ProfileImage);
                    existing.ProfileImageUrl = newUrl;
                }

                var result = await _barbers.UpdateBarber(existing);

                if (result == -1)
                {
                    DeleteImage(newUrl);
                    model.ExistingImageUrl = oldUrl;
                    ModelState.AddModelError(nameof(model.PhoneNumber),
                        "Another barber already uses this phone number.");
                    return View(model);
                }
                if (result == 0)
                {
                    DeleteImage(newUrl);
                    return NotFound();
                }

                if (newUrl != null) DeleteImage(oldUrl);

                TempData["successful"] = $"{existing.FullName} was updated.";
                return RedirectToAction(nameof(Barbers));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);   // or ILogger
                DeleteImage(newUrl);
                model.ExistingImageUrl = existing.ProfileImageUrl == newUrl ? null : existing.ProfileImageUrl;
                ModelState.AddModelError("", "Something went wrong while saving. Please try again.");
                return View(model);
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBarber(int id)
        {
            try
            {
                var existing = await _barbers.GetBarberById(id);
                if (existing == null) return NotFound();

                var result = await _barbers.SoftDeleteBarber(id);

                TempData[result == 1 ? "successful" : "unsuccessful"] =
                    result == 1 ? $"{existing.FullName} was moved to the restore page." : "Barber not found.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "An error occurred while deleting the barber.";
            }

            return RedirectToAction(nameof(Barbers));
        }

        // ---------- Restore pages ----------

        [HttpGet]
        public async Task<IActionResult> DeletedBarbers()
        {
            try
            {
                var list = (await _barbers.GetDeletedBarbers()).ToList();
                return View("DeletedBarbers", list);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "An error occurred while loading the deleted barbers.";
                return View("DeletedBarbers", new List<DeletedBarber>());
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreBarber(int id)
        {
            try
            {
                var result = await _barbers.RestoreBarber(id);
                if (result == 1) TempData["successful"] = "Barber restored.";
                else if (result == -1) TempData["unsuccessful"] = "Another barber now uses this phone number, so this barber can't be restored.";
                else TempData["unsuccessful"] = "Barber not found.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "An error occurred while restoring the barber.";
            }
            return RedirectToAction("DeletedBarbers");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> PurgeBarber(int id)
        {
            try
            {
                var deleted = (await _barbers.GetDeletedBarbers()).FirstOrDefault(b => b.BarberID == id);
                var result = await _barbers.PurgeBarber(id);

                if (result == 1)
                {
                    if (deleted != null) DeleteImage(deleted.ProfileImageUrl);
                    TempData["successful"] = "Barber permanently deleted.";
                }
                else if (result == -1) TempData["unsuccessful"] = "This barber has bookings and can't be permanently deleted.";
                else TempData["unsuccessful"] = "Barber not found.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "An error occurred while deleting the barber.";
            }
            return RedirectToAction("DeletedBarbers");
        }

        // ---------- Calendar ----------

        [HttpGet]
        public async Task<IActionResult> Calendar(string? date)
        {
            var vm = new CalendarViewModel
            {
                Date = ParseDay(date),
                Today = AvailabilityCalculator.NowLocal().Date
            };

            if (vm.Date.DayOfWeek == DayOfWeek.Sunday) vm.Date = vm.Date.AddDays(1);

            try
            {
                vm.Bookings = (await _barbers.GetDayBookings(vm.Date)).ToList();
                vm.Barbers = await GetActiveBarbersAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);   // or ILogger
                TempData["unsuccessful"] = "An error occurred while loading the calendar.";
            }

            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBookingStatus(int id, string status, string? date)
        {
            try
            {
                var result = await _barbers.UpdateBookingStatus(id, status);

                if (result == 1)
                {
                    var emailSent = false;
                    try
                    {
                        var bookingEmail = await _pm.GetBookingEmailById(id);
                        //if (bookingEmail != null) emailSent = SendBookingEmail(bookingEmail, true);
                    }
                    catch (Exception ex)
                    {
                        // Email problem only; the status is already saved
                        System.Diagnostics.Debug.WriteLine(ex);
                    }

                    var text = status == "Completed" ? "Booking marked as completed." : "Booking cancelled.";
                    TempData["successful"] = emailSent ? text + " The client was emailed." : text;
                }
                else if (result == -1)
                    TempData["unsuccessful"] = "Only bookings that are still 'Booked' can be changed.";
                else
                    TempData["unsuccessful"] = "That booking could not be found.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "An error occurred while updating the booking.";
            }

            return RedirectToAction(nameof(Calendar), new { date });
        }

        // ---------- Add booking (phone-in / walk-in) ----------

        [HttpGet]
        public async Task<IActionResult> AddBooking(string? date, string? time, int barberId = 0)
        {
            var startDay = ParseDay(date);
            if (startDay.DayOfWeek == DayOfWeek.Sunday) startDay = startDay.AddDays(1);

            var model = new AdminBookingViewModel
            {
                Date = startDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Time = time ?? "",
                BarberID = barberId
            };

            await LoadBookingListsAsync(model);
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBooking(AdminBookingViewModel model)
        {
            model.FirstName = (model.FirstName ?? "").Trim();
            model.LastName = (model.LastName ?? "").Trim();
            model.PhoneNumber = (model.PhoneNumber ?? "").Replace(" ", "").Trim();
            model.Email = (model.Email ?? "").Trim();
            ModelState.Clear();
            TryValidateModel(model);

            await LoadBookingListsAsync(model);

            var phone = NormalizePhone(model.PhoneNumber);
            if (phone == null)
                ModelState.AddModelError(nameof(model.PhoneNumber),
                    "Enter a valid South African phone number, e.g. 071 123 4567.");

            DateTime day = default;
            TimeSpan start = default;
            if (day.Date < AvailabilityCalculator.NowLocal().Date)
                ModelState.AddModelError(nameof(model.Date), "The date cannot be in the past.");
            if (!TryParseSlot(model.Date, model.Time, out day, out start))
                ModelState.AddModelError("", "Please choose a date and a time.");
            if (day != default && day.DayOfWeek == DayOfWeek.Sunday)
                ModelState.AddModelError(nameof(model.Date), "We are closed on Sundays. Please choose another day.");

            if (!ModelState.IsValid) return View(model);

            try
            {
                var result = await _pm.CreateBooking(new BookingCreateRequest
                {
                    FirstName = model.FirstName.Trim(),
                    LastName = model.LastName.Trim(),
                    PhoneNumber = phone!,
                    Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
                    MarketingOptIn = false,
                    ServiceID = model.ServiceID,
                    BarberID = model.BarberID,
                    AppointmentDate = day,
                    AppointmentTime = start,
                    IsDyeAdded = model.Dye,
                    DyePrice = DyePrice,
                    BookingNotes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim()
                });

                if (result.Code == 1)
                {
                    var note = "";

                    if (string.IsNullOrWhiteSpace(model.Email))
                    {
                        note = " No email address, so no confirmation was sent.";
                    }
                    else if (result.BookingRef.HasValue)
                    {
                        var emailSent = false;
                        try
                        {
                            var bookingEmail = await _pm.GetBookingEmail(result.BookingRef.Value);
                            if (bookingEmail != null) emailSent = SendBookingEmail(bookingEmail, false);
                        }
                        catch (Exception ex)
                        {
                            // Email problem only; the booking is already saved
                            System.Diagnostics.Debug.WriteLine(ex);
                        }

                        note = emailSent
                            ? " Confirmation email sent."
                            : " The confirmation email could not be sent.";
                    }

                    TempData["successful"] = $"Booking added for {model.FirstName.Trim()} {model.LastName.Trim()}.{note}";
                    return RedirectToAction(nameof(Calendar), new { date = model.Date });
                }

                ModelState.AddModelError("", result.Code switch
                {
                    -1 => "That time has just been taken. Please choose another time.",
                    -2 => "This service is no longer available.",
                    -3 => "That date or time is not valid (past, outside opening hours, or a Sunday).",
                    -4 => "The selected barber is not available.",
                    _ => "The booking could not be saved. Please try again."
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                ModelState.AddModelError("", "Something went wrong while saving. Please try again.");
            }

            return View(model);
        }
        // statusChanged = false -> "booking confirmed" email, true -> "status changed" email
        private bool SendBookingEmail(BookingEmail booking, bool statusChanged)
        {
            if (booking == null || string.IsNullOrWhiteSpace(booking.ClientEmail)) return false;

            // Gmail needs TLS 1.2+. Harmless on .NET 6 and later.
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            // The app password is often pasted with spaces ("abcd efgh ijkl mnop"). Gmail wants no spaces.
            var password = (_configuration["SmtpSettings:Password"] ?? "").Replace(" ", "");

            using var smtpClient = new SmtpClient(_configuration["SmtpSettings:Host"])
            {
                Port = int.Parse(_configuration["SmtpSettings:Port"]),
                Credentials = new NetworkCredential(_configuration["SmtpSettings:UserName"], password),
                EnableSsl = bool.Parse(_configuration["SmtpSettings:EnableSsl"]),
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,   // must come BEFORE Credentials is used; see note below
                Timeout = 15000
            };

            using var mailMessage = new MailMessage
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
                ? $"The status of your <strong>{WebUtility.HtmlEncode(service)}</strong> with <strong>{WebUtility.HtmlEncode(booking.BarberName)}</strong> has been changed to <strong>{WebUtility.HtmlEncode(booking.Status)}</strong>."
                : $"Your booking for <strong>{WebUtility.HtmlEncode(service)}</strong> with <strong>{WebUtility.HtmlEncode(booking.BarberName)}</strong> has been confirmed.";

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
            catch (Exception ex)
            {
                // ex.ToString() includes the InnerException, which holds the real reason
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return false;
            }
        }
        // Fills in a returning client's name and email from their phone number
        [HttpGet]
        public async Task<IActionResult> ClientLookup(string? phone)
        {
            var normalized = NormalizePhone(phone);
            if (normalized == null) return Json(new { found = false });

            var client = await _barbers.FindClientByPhone(normalized);
            if (client == null) return Json(new { found = false });

            return Json(new { found = true, firstName = client.FirstName, lastName = client.LastName, email = client.Email });
        }

        // ---------- helpers ----------

        private async Task<List<BarberInfo>> GetActiveBarbersAsync()
        {
            var data = await _barbers.GetAllBarberData(1, 200);
            return data.Barbers.Where(b => b.IsActive).ToList();
        }

        private async Task LoadBookingListsAsync(AdminBookingViewModel model)
        {
            model.Barbers = await GetActiveBarbersAsync();
            model.Services = (await _barbers.GetAllServiceData(1, 200)).Service.Where(s => s.IsActive).ToList();
            model.DyePrice = DyePrice;
            model.TodayIso = AvailabilityCalculator.NowLocal().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        private static DateTime ParseDay(string? date)
        {
            return DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                       DateTimeStyles.None, out var d)
                ? d.Date
                : AvailabilityCalculator.NowLocal().Date;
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

        [HttpGet]
        public async Task<IActionResult> Services(string? search, int PageNumber = 1, int PageSize = 10)
        {
            if (PageNumber < 1) PageNumber = 1;
            if (PageSize < 1 || PageSize > 50) PageSize = 10;

            try
            {
                var viewModel = await _barbers.GetAllServiceData(PageNumber, PageSize, search);
                return View("Services", viewModel);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);   // or ILogger
                TempData["unsuccessful"] = "An error occurred while loading the services.";
                return View("Services", new ViewModelService());
            }
        }
        [HttpGet]
        public IActionResult CreateService()
        { 
            return View(new HairServiceFormViewModel());
        } 

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateService(HairServiceFormViewModel model)
        {
            if (model.DurationMinutes % 5 != 0)
                ModelState.AddModelError(nameof(model.DurationMinutes), "Duration must be in steps of 5 minutes.");

            if (!HairServiceFormViewModel.ServiceTypes.Contains(model.ServiceType))
                ModelState.AddModelError(nameof(model.ServiceType), "Select a service type from the list.");

            ValidateServiceImage(model.ImageFile);
            if (!ModelState.IsValid) return View(model);

            string? fileName = null;
            try
            {
                fileName = await SaveServiceImageAsync(model.ImageFile);

                var service = new HairService
                {
                    ServiceName = model.ServiceName.Trim(),
                    ServiceType = model.ServiceType,
                    Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
                    Price = model.Price,
                    DurationMinutes = model.DurationMinutes,
                    IsActive = model.IsActive,
                    ImageFileName = fileName
                };

                var newId = await _barbers.AddService(service);
                if (newId == -1)
                {
                    DeleteServiceImage(fileName);
                    ModelState.AddModelError(nameof(model.ServiceName),
                        "A service with this name and type already exists.");
                    return View(model);
                }

                TempData["successful"] = $"\"{service.ServiceName}\" was added.";
                return RedirectToAction(nameof(Services));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                DeleteServiceImage(fileName);
                ModelState.AddModelError("", "Something went wrong while saving. Please try again.");
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditService(int ServiceID)
        {
            var s = await _barbers.GetServiceDetailsById(ServiceID);

            if (s == null)
            {
                TempData["unsuccessful"] = "Service not found.";
                return RedirectToAction(nameof(Services));
            }

            return View(new HairServiceFormViewModel
            {
                ServiceID = s.ServiceID,
                ServiceName = s.ServiceName,
                ServiceType = s.ServiceType,
                Description = s.Description,
                Price = s.Price,
                DurationMinutes = s.DurationMinutes,
                IsActive = s.IsActive,
                ExistingImageFileName = s.ImageFileName
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditService(HairServiceFormViewModel model)
        {
            var existing = await _barbers.GetServiceDetailsById(model.ServiceID);

            if (existing == null)
            {
                TempData["unsuccessful"] = "Service not found.";
                return RedirectToAction(nameof(Services));
            }

            ValidateServiceImage(model.ImageFile);

            if (model.DurationMinutes % 5 != 0)
                ModelState.AddModelError(nameof(model.DurationMinutes), "Duration must be in steps of 5 minutes.");

            if (!HairServiceFormViewModel.ServiceTypes.Contains(model.ServiceType))
                ModelState.AddModelError(nameof(model.ServiceType), "Select a service type from the list.");

            if (!ModelState.IsValid)
            {
                model.ExistingImageFileName = existing.ImageFileName;
                return View(model);
            }

            string? newFile = null;
            var oldFile = existing.ImageFileName;

            try
            {
                var updated = new HairService
                {
                    ServiceID = model.ServiceID,                     // from the hidden field
                    ServiceName = model.ServiceName.Trim(),
                    ServiceType = model.ServiceType,
                    Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
                    Price = model.Price,
                    DurationMinutes = model.DurationMinutes,
                    IsActive = model.IsActive,
                    ImageFileName = existing.ImageFileName
                };

                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    newFile = await SaveServiceImageAsync(model.ImageFile);
                    existing.ImageFileName = newFile;
                }

                var result = await _barbers.UpdateService(existing);

                if (result == 1)
                {
                    if (newFile != null) DeleteServiceImage(oldFile);
                    TempData["successful"] = $"\"{existing.ServiceName}\" was updated.";
                    return RedirectToAction(nameof(Services));
                }

                DeleteServiceImage(newFile);
                model.ExistingImageFileName = oldFile;

                if (result == -1)
                    ModelState.AddModelError(nameof(model.ServiceName), "Another service with this name and type already exists.");
                else
                    ModelState.AddModelError("", "Failed to update the service.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                DeleteServiceImage(newFile);
                model.ExistingImageFileName = oldFile;
                ModelState.AddModelError("", "An error occurred while updating the service.");
            }

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteService(int id)
        {
            try
            {
                var existing = await _pm.GetServiceDetailsById(id);
                if (existing == null) return NotFound();

                var result = await _barbers.SoftDeleteService(id);

                TempData[result == 1 ? "successful" : "unsuccessful"] =
                    result == 1 ? $"\"{existing.ServiceName}\" was moved to the restore page." : "Service not found.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "An error occurred while deleting the service.";
            }

            return RedirectToAction(nameof(Services));
        }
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

        // ---------- Restore pages ----------
        [HttpGet]
        public async Task<IActionResult> DeletedServices()
        {
            try
            {
                var list = (await _barbers.GetDeletedServices()).ToList();
                return View("DeletedServices", list);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "An error occurred while loading the deleted services.";
                return View("DeletedServices", new List<DeletedService>());
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreService(int id)
        {
            try
            {
                var result = await _barbers.RestoreService(id);
                if (result == 1) TempData["successful"] = "Service restored.";
                else if (result == -1) TempData["unsuccessful"] = "A service with the same name and type already exists, so this one can't be restored.";
                else TempData["unsuccessful"] = "Service not found.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "An error occurred while restoring the service.";
            }
            return RedirectToAction("DeletedServices");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> PurgeService(int id)
        {
            try
            {
                var deleted = (await _barbers.GetDeletedServices()).FirstOrDefault(s => s.ServiceID == id);
                var result = await _barbers.PurgeService(id);

                if (result == 1)
                {
                    if (deleted != null) DeleteServiceImage(deleted.ImageFileName);
                    TempData["successful"] = "Service permanently deleted.";
                }
                else if (result == -1) TempData["unsuccessful"] = "This service has bookings and can't be permanently deleted.";
                else TempData["unsuccessful"] = "Service not found.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "An error occurred while deleting the service.";
            }
            return RedirectToAction("DeletedServices");
        }

        // ---------- Client directory ----------

        [HttpGet]
        public async Task<IActionResult> Clients(string? search, string status = "All", string type = "All",
                                         int PageNumber = 1, int PageSize = 10)
        {
            if (PageNumber < 1) PageNumber = 1;
            if (PageSize < 1 || PageSize > 50) PageSize = 10;
            if (status != "Active" && status != "Inactive") status = "All";
            if (type != "Registered" && type != "Guest") type = "All";

            try
            {
                var viewModel = await _barbers.GetAllClientData(PageNumber, PageSize, search, status, type);
                return View("Clients", viewModel);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);   // or ILogger
                TempData["unsuccessful"] = "An error occurred while loading the clients.";
                return View("Clients", new ViewModelClients());
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SetClientActive(int? clientId, int? userId, bool isActive,
            string? search, string status = "All", string type = "All", int pageNumber = 1)
        {
            try
            {
                var result = await _barbers.SetClientActive(clientId, userId, isActive);

                TempData[result == 1 ? "successful" : "unsuccessful"] = result == 1
                    ? (isActive ? "Client activated. They can sign in again." : "Client deactivated. They can no longer sign in.")
                    : "That client could not be found.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "An error occurred while updating the client.";
            }

            return RedirectToAction(nameof(Clients), new { search, status, type, PageNumber = pageNumber });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteClient(int? clientId, int? userId,
            string? search, string status = "All", string type = "All", int pageNumber = 1)
        {
            try
            {
                var result = await _barbers.DeleteClient(clientId, userId);

                if (result == 1) TempData["successful"] = "Client deleted.";
                else if (result == -1)
                    TempData["unsuccessful"] = "This client has bookings and can't be deleted. Deactivate them instead.";
                else TempData["unsuccessful"] = "That client could not be found.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "An error occurred while deleting the client.";
            }

            return RedirectToAction(nameof(Clients), new { search, status, type, PageNumber = pageNumber });
        }
        // ---------- Reports ----------
        // ---------- Reports ----------

        [HttpGet]
        public async Task<IActionResult> Reports(string period = "Week", string? date = null)
        {
            if (period != "Month") period = "Week";

            DateTime anchor = ParseDay(date);
            DateTime today = AvailabilityCalculator.NowLocal().Date;

            (DateTime start, DateTime end) = PeriodRange(period, anchor);
            DateTime prevAnchor = period == "Month" ? start.AddMonths(-1) : start.AddDays(-7);
            DateTime nextAnchor = period == "Month" ? start.AddMonths(1) : start.AddDays(7);
            (DateTime prevStart, DateTime prevEnd) = PeriodRange(period, prevAnchor);

            var inv = CultureInfo.InvariantCulture;
            var title = period == "Month"
                ? start.ToString("MMMM yyyy", inv)
                : $"{start.ToString("d MMM", inv)} - {end.ToString("d MMM yyyy", inv)}";

            try
            {
                var vm = await _barbers.GetReport(start, end, prevStart, prevEnd);
                vm.Period = period;
                vm.Title = title;
                vm.PrevAnchor = prevAnchor.ToString("yyyy-MM-dd", inv);
                vm.NextAnchor = nextAnchor.ToString("yyyy-MM-dd", inv);
                vm.TodayAnchor = today.ToString("yyyy-MM-dd", inv);
                return View("Reports", vm);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "An error occurred while loading the report.";
                return View("Reports", new ReportViewModel
                {
                    Period = period,
                    From = start,
                    To = end,
                    Title = title,
                    PrevAnchor = prevAnchor.ToString("yyyy-MM-dd", inv),
                    NextAnchor = nextAnchor.ToString("yyyy-MM-dd", inv),
                    TodayAnchor = today.ToString("yyyy-MM-dd", inv)
                });
            }
        }

        private static (DateTime From, DateTime To) PeriodRange(string period, DateTime anchor)
        {
            if (period == "Month")
            {
                var first = new DateTime(anchor.Year, anchor.Month, 1);
                return (first, first.AddMonths(1).AddDays(-1));
            }

            var monday = anchor.Date.AddDays(-(((int)anchor.DayOfWeek + 6) % 7));
            return (monday, monday.AddDays(5));
        }

        [HttpGet]
        public async Task<IActionResult> ReportsPdf(string period = "Week", string? date = null)
        {
            if (period != "Month") period = "Week";

            DateTime anchor = ParseDay(date);
            (DateTime start, DateTime end) = PeriodRange(period, anchor);
            DateTime prevAnchor = period == "Month" ? start.AddMonths(-1) : start.AddDays(-7);
            (DateTime prevStart, DateTime prevEnd) = PeriodRange(period, prevAnchor);

            var inv = CultureInfo.InvariantCulture;
            var isMonth = period == "Month";
            var thisLabel = isMonth ? "This month" : "This week";
            var prevLabel = isMonth ? "Last month" : "Last week";
            var title = isMonth
                ? start.ToString("MMMM yyyy", inv)
                : $"{start.ToString("d MMM", inv)} - {end.ToString("d MMM yyyy", inv)}";

            ReportViewModel vm;
            try
            {
                vm = await _barbers.GetReport(start, end, prevStart, prevEnd);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "An error occurred while generating the PDF.";
                return RedirectToAction("Reports", new { period, date });
            }

            var s = vm.Summary;

            const string navy = "#2F4A7D";
            const string dark = "#14143D";
            const string teal = "#CFE3E3";
            const string blue = "#7BB6C9";
            const string rowGrey = "#E4E4E4";

            const string website = "www.kasibarber.co.za";
            const string email = "info@kasibarber.co.za";
            const string phone = "042 045 6855";

            byte[]? logoBytes = null;
            var logoPath = Path.Combine(_env.WebRootPath, "Logo.jpg");
            if (System.IO.File.Exists(logoPath)) logoBytes = System.IO.File.ReadAllBytes(logoPath);

            string Money(decimal v) => "R " + v.ToString("#,##0", inv);

            string Var(decimal current, decimal previous) =>
                previous == 0 ? "-" : ((current - previous) / previous * 100).ToString("+0.0;-0.0", inv) + "%";

            var groups = isMonth
                ? vm.Days.GroupBy(d => (d.DayDate.Day - 1) / 7)
                    .OrderBy(g => g.Key)
                    .Select(g => (Label: $"Week {g.Key + 1}", Bookings: g.Sum(d => d.Bookings), Collected: g.Sum(d => d.Collected), Expected: g.Sum(d => d.Expected)))
                    .ToList()
                : vm.Days
                    .Select(d => (Label: d.DayDate.ToString("ddd d", inv), Bookings: d.Bookings, Collected: d.Collected, Expected: d.Expected))
                    .ToList();

            var topBarber = vm.Barbers.Where(b => b.Bookings > 0).OrderByDescending(b => b.Collected).FirstOrDefault();
            var topService = vm.Services.OrderByDescending(x => x.Bookings).FirstOrDefault();
            var bestDay = vm.Days.Where(d => d.Expected > 0).OrderByDescending(d => d.Collected).FirstOrDefault();

            var intro = $"For {title}, Kasi Barber recorded {s.Bookings} booking(s), of which {s.Completed} were completed, " +
                        $"collecting {Money(s.Collected)} out of an expected {Money(s.Expected)}.";

            var insights = $"{s.Cancelled} booking(s) were cancelled and {s.NewClients} new client(s) joined. " +
                           (topService != null ? $"The most booked service was {topService.ServiceName} with {topService.Bookings} booking(s). " : "") +
                           (topBarber != null ? $"{topBarber.BarberName} collected the most revenue at {Money(topBarber.Collected)}. " : "") +
                           (bestDay != null ? $"The strongest day was {bestDay.DayDate.ToString("dddd d MMM", inv)} with {Money(bestDay.Collected)} collected." : "");

            void Heading(ColumnDescriptor col, string text)
            {
                col.Item().PaddingBottom(6).Text(text).FontSize(11).Bold().FontColor(dark);
            }

            void Grid(IContainer container, string[] headers, List<string[]> rows)
            {
                container.Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(2.4f);
                        for (int i = 1; i < headers.Length; i++) c.RelativeColumn(1.3f);
                    });

                    table.Header(h =>
                    {
                        foreach (var text in headers)
                        {
                            h.Cell().Background(navy).Border(0.5f).BorderColor(Colors.White)
                                .Padding(5).Text(text).FontSize(8).Bold().FontColor(Colors.White);
                        }
                    });

                    for (int r = 0; r < rows.Count; r++)
                    {
                        string bg = r % 2 == 0 ? "#FFFFFF" : rowGrey;
                        foreach (var cell in rows[r])
                        {
                            table.Cell().Background(bg).Border(0.5f).BorderColor(Colors.Grey.Medium)
                                .Padding(5).Text(cell).FontSize(8);
                        }
                    }
                });
            }

            var dashes = groups.Select(_ => "-").ToArray();

            var kpiHeaders = new[] { "KPI Name", thisLabel, prevLabel, "Variance" }
                .Concat(groups.Select(g => g.Label)).ToArray();

            var kpiRows = new List<string[]>
            {
                new[] { "Revenue collected", Money(s.Collected), Money(s.PrevCollected), Var(s.Collected, s.PrevCollected) }
                    .Concat(groups.Select(g => Money(g.Collected))).ToArray(),
                new[] { "Bookings", s.Bookings.ToString(), s.PrevBookings.ToString(), Var(s.Bookings, s.PrevBookings) }
                    .Concat(groups.Select(g => g.Bookings.ToString())).ToArray(),
                new[] { "Cancelled", s.Cancelled.ToString(), s.PrevCancelled.ToString(), Var(s.Cancelled, s.PrevCancelled) }
                    .Concat(dashes).ToArray(),
                new[] { "New clients", s.NewClients.ToString(), "-", "-" }.Concat(dashes).ToArray(),
                new[] { "Average per completed cut", Money(vm.AverageBooking), "-", "-" }.Concat(dashes).ToArray()
            };

                    var finHeaders = new[] { "Metric", thisLabel, prevLabel, "Variance" }
                        .Concat(groups.Select(g => g.Label)).ToArray();

                    var finRows = new List<string[]>
            {
                new[] { "Revenue collected", Money(s.Collected), Money(s.PrevCollected), Var(s.Collected, s.PrevCollected) }
                    .Concat(groups.Select(g => Money(g.Collected))).ToArray(),
                new[] { "Revenue expected", Money(s.Expected), "-", "-" }
                    .Concat(groups.Select(g => Money(g.Expected))).ToArray(),
                new[] { "Still to collect", Money(s.Expected - s.Collected), "-", "-" }
                    .Concat(groups.Select(g => Money(g.Expected - g.Collected))).ToArray()
            };

                    var barberRows = vm.Barbers.Where(b => b.Bookings > 0).Select(b => new[]
                    {
                b.BarberName, b.Bookings.ToString(), b.Completed.ToString(), Money(b.Collected), Money(b.Expected)
            }).ToList();

                    var serviceRows = vm.Services.Select(x => new[]
                    {
                x.ServiceName, x.Bookings.ToString(), Money(x.Collected), Money(x.Expected)
            }).ToList();

            QuestPDF.Settings.License = LicenseType.Community;

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(0);
                    page.PageColor("#F3F6F6");
                    page.DefaultTextStyle(x => x.FontSize(9).FontColor(dark));

                    page.Content().Column(col =>
                    {
                        col.Item().PaddingHorizontal(30).PaddingTop(30).PaddingBottom(20).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text(title).FontSize(9);
                                c.Item().PaddingTop(6).Text(isMonth ? "Monthly\nBusiness\nReport" : "Weekly\nBusiness\nReport")
                                    .FontSize(30).Bold().FontColor(navy).LineHeight(1.05f);
                            });

                            row.ConstantItem(20);

                            row.RelativeItem(1.3f).Column(c =>
                            {
                                c.Item().Row(r =>
                                {
                                    if (logoBytes != null)
                                    {
                                        r.ConstantItem(38).Height(38).Image(logoBytes).FitArea();
                                        r.ConstantItem(10);
                                    }
                                    r.RelativeItem().AlignMiddle().Text("Kasi Barber").FontSize(18).Bold();
                                });
                                c.Item().PaddingTop(6).Width(60).Height(3).Background(navy);
                                c.Item().PaddingTop(10).Text(intro).FontSize(9).LineHeight(1.3f);
                            });
                        });

                        col.Item().Background(teal).PaddingHorizontal(30).PaddingVertical(14).Column(c =>
                        {
                            Heading(c, "Key Performance Indicators (KPIs):");
                            c.Item().Element(e => Grid(e, kpiHeaders, kpiRows));
                        });

                        col.Item().PaddingHorizontal(30).PaddingVertical(14).Column(c =>
                        {
                            Heading(c, "Performance Insights:");
                            c.Item().Text(insights).LineHeight(1.35f);
                        });

                        col.Item().Background(blue).PaddingHorizontal(30).PaddingVertical(14).Column(c =>
                        {
                            Heading(c, "Financial Summary:");
                            c.Item().Element(e => Grid(e, finHeaders, finRows));
                        });

                        col.Item().PaddingHorizontal(30).PaddingTop(16).Column(c =>
                        {
                            Heading(c, "By Barber:");
                            if (barberRows.Count == 0)
                                c.Item().Text("No bookings in this period.");
                            else
                                c.Item().Element(e => Grid(e,
                                    new[] { "Barber", "Bookings", "Completed", "Collected", "Expected" }, barberRows));
                        });

                        col.Item().PaddingHorizontal(30).PaddingTop(16).Column(c =>
                        {
                            Heading(c, "Popular Services:");
                            if (serviceRows.Count == 0)
                                c.Item().Text("No bookings in this period.");
                            else
                                c.Item().Element(e => Grid(e,
                                    new[] { "Service", "Bookings", "Collected", "Expected" }, serviceRows));
                        });

                        col.Item().PaddingHorizontal(30).PaddingVertical(18).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                Heading(c, "Business Highlights:");
                                c.Item().Text($"•  {s.Completed} completed booking(s)");
                                c.Item().Text($"•  {Money(s.Collected)} collected");
                                c.Item().Text($"•  {s.DyeCount} booking(s) with dye");
                                c.Item().Text($"•  {s.NewClients} new client(s)");
                            });

                            row.ConstantItem(20);

                            row.RelativeItem().Background(navy).Padding(14).Text(
                                $"{title} ended with {Money(s.Collected)} collected from {s.Completed} completed booking(s). " +
                                "Keeping cancellations low and filling quiet days are the key focus areas.")
                                .FontColor(Colors.White).LineHeight(1.35f);
                        });
                    });

                    page.Footer().Background(dark).PaddingVertical(14).PaddingHorizontal(30).Row(row =>
                    {
                        row.RelativeItem().Text(website).FontColor(Colors.White).FontSize(9);
                        row.RelativeItem().AlignCenter().Text(email).FontColor(Colors.White).FontSize(9);
                        row.RelativeItem().AlignCenter().Text(phone).FontColor(Colors.White).FontSize(9);
                        row.ConstantItem(70).AlignRight().Text(t =>
                        {
                            t.DefaultTextStyle(x => x.FontSize(8).FontColor(Colors.White));
                            t.Span("Page ");
                            t.CurrentPageNumber();
                            t.Span(" of ");
                            t.TotalPages();
                        });
                    });
                });
            }).GeneratePdf();

            var fileName = $"Report-{start.ToString("yyyy-MM-dd", inv)}.pdf";
            Response.Headers["Content-Disposition"] = $"inline; filename=\"{fileName}\"";
            return File(pdf, "application/pdf");
        }
    }
}
