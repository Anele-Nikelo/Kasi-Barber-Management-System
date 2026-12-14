using Barber.Data.Models.Domains;
using Barber.Data.Models.ViewModels;
using Barber.Data.Repositories;
using Barber.Data.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;

namespace Barber.UI.Controllers
{
    [Authorize(Roles = "Client")]
    public class ClientController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IBookingRepository _clients;
        private const decimal DyePrice = 20.00m;

        public ClientController(IBookingRepository clients, IWebHostEnvironment env, IConfiguration configuration)
        {
            _clients = clients;
            _env = env;
            _configuration = configuration;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Runs before every action (Dashboard, Book, CreateBooking, Profile, ...)
            ViewData["UserID"] = User.FindFirstValue(ClaimTypes.NameIdentifier);
            base.OnActionExecuting(context);
        }
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            // The UserID comes from the login cookie, never from the URL
            var idText = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idText, out var userId))
            {
                return RedirectToAction("SignIn", "Home");
            }

            try
            {
                var viewModel = await _clients.GetClientDashboard(userId, AvailabilityCalculator.NowLocal());
                return View(viewModel);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);   // or ILogger
                TempData["unsuccessful"] = "An error occurred while loading your dashboard.";
                return View(new ClientDashboardViewModel());
            }
        }
        // ---------- My Bookings ----------

        [HttpGet]
        public async Task<IActionResult> Book(string filter = "All", int PageNumber = 1, int PageSize = 10)
        {
            if (!TryGetUserId(out var userId)) return RedirectToAction("SignIn", "Home");

            if (PageNumber < 1) PageNumber = 1;
            if (PageSize < 1 || PageSize > 50) PageSize = 10;
            if (filter != "Upcoming" && filter != "Past" && filter != "Cancelled") filter = "All";

            try
            {
                var viewModel = await _clients.GetClientBookings(userId, AvailabilityCalculator.NowLocal(), filter, PageNumber, PageSize);
                return View("Book", viewModel);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);   // or ILogger
                TempData["unsuccessful"] = "An error occurred while loading your bookings.";
                return View("Book", new ViewModelClientBookings());
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(int id, string filter = "All", int pageNumber = 1)
        {
            if (!TryGetUserId(out var userId)) return RedirectToAction("SignIn", "Home");

            try
            {
                var result = await _clients.CancelClientBooking(userId, id, AvailabilityCalculator.NowLocal());

                if (result == 1)
                {
                    var emailSent = false;
                    try
                    {
                        var bookingEmail = await _clients.GetBookingEmailById(id);
                        if (bookingEmail != null) emailSent = SendBookingEmail(bookingEmail, true);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine(ex);   // email problem only; the booking is already cancelled
                    }
                    TempData["successful"] = emailSent ? "Booking cancelled. A confirmation email was sent." : "Booking cancelled.";
                }
                else if (result == -1) TempData["unsuccessful"] = "Only confirmed bookings can be cancelled.";
                else if (result == -2) TempData["unsuccessful"] = "This appointment has already started and can't be cancelled.";
                else TempData["unsuccessful"] = "That booking could not be found.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "An error occurred while cancelling the booking.";
            }

            return RedirectToAction(nameof(Book), new { filter, PageNumber = pageNumber });
        }

        // ---------- Book an appointment ----------

        // serviceId / barberId are used by the Rebook button
        [HttpGet]
        public async Task<IActionResult> CreateBooking(int serviceId = 0, int barberId = 0, string? date = null)
        {
            if (!TryGetUserId(out var userId)) return RedirectToAction("SignIn", "Home");

            var client = await _clients.GetClientByUser(userId);
            if (client == null)
            {
                TempData["unsuccessful"] = "We could not find your client profile.";
                return RedirectToAction(nameof(Dashboard));
            }

            var startDay = ParseDay(date);
            if (startDay.DayOfWeek == DayOfWeek.Sunday) startDay = startDay.AddDays(1);

            var model = new ClientBookingFormViewModel
            {
                ServiceID = serviceId,
                BarberID = barberId,
                Date = startDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            };

            await LoadFormAsync(model, client);
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBooking(ClientBookingFormViewModel model)
        {
            if (!TryGetUserId(out var userId)) return RedirectToAction("SignIn", "Home");

            var client = await _clients.GetClientByUser(userId);
            if (client == null) return RedirectToAction(nameof(Dashboard));

            await LoadFormAsync(model, client);

            DateTime day = default;
            TimeSpan start = default;
            if (!TryParseSlot(model.Date, model.Time, out day, out start))
                ModelState.AddModelError("", "Please choose a date and a time.");
            if (day != default && day.DayOfWeek == DayOfWeek.Sunday)
                ModelState.AddModelError(nameof(model.Date), "We are closed on Sundays. Please choose another day.");

            if (!ModelState.IsValid) return View(model);

            try
            {
                // Name, phone and email come from the saved profile, not from the form
                var result = await _clients.CreateBooking(new BookingCreateRequest
                {
                    FirstName = client.FirstName,
                    LastName = client.LastName,
                    PhoneNumber = client.PhoneNumber,
                    Email = string.IsNullOrWhiteSpace(client.Email) ? null : client.Email,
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
                    var emailSent = false;
                    try
                    {
                        if (result.BookingRef.HasValue && !string.IsNullOrWhiteSpace(client.Email))
                        {
                            var bookingEmail = await _clients.GetBookingEmail(result.BookingRef.Value);
                            if (bookingEmail != null) emailSent = SendBookingEmail(bookingEmail, false);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine(ex);   // email problem only; the booking is saved
                    }

                    TempData["successful"] = emailSent
                        ? "Your booking is confirmed. A confirmation email was sent."
                        : "Your booking is confirmed.";
                    return RedirectToAction(nameof(Book));
                }

                ModelState.AddModelError("", result.Code switch
                {
                    -1 => "Sorry, that time was just taken. Please choose another time.",
                    -2 => "This service is no longer available.",
                    -3 => "That date or time is not valid (past, outside opening hours, or a Sunday).",
                    -4 => "The selected barber is not available.",
                    _ => "We could not save your booking. Please try again."
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                ModelState.AddModelError("", "Something went wrong while saving your booking. Please try again.");
            }

            return View(model);
        }
        // statusChanged = false -> "booking confirmed" email, true -> "status changed" email
        private bool SendBookingEmail(BookingEmail booking, bool statusChanged)
        {
            if (booking == null || string.IsNullOrWhiteSpace(booking.ClientEmail)) return false;

            var password = (_configuration["SmtpSettings:Password"] ?? "").Replace(" ", "");

            using var smtpClient = new SmtpClient(_configuration["SmtpSettings:Host"])
            {
                Port = int.Parse(_configuration["SmtpSettings:Port"]),
                EnableSsl = bool.Parse(_configuration["SmtpSettings:EnableSsl"]),
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_configuration["SmtpSettings:UserName"], password),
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
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return false;
            }
        }

        // ---------- helpers ----------

        private bool TryGetUserId(out int userId)
        {
            return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
        }

        private async Task LoadFormAsync(ClientBookingFormViewModel model, ClientInfo client)
        {
            model.ClientName = $"{client.FirstName} {client.LastName}".Trim();
            model.PhoneNumber = client.PhoneNumber;
            model.Email = client.Email;
            model.Services = (await _clients.GetAllServices()).ToList();
            model.Barbers = (await _clients.GetActiveBarbers()).ToList();
            model.DyePrice = DyePrice;
            model.TodayIso = AvailabilityCalculator.NowLocal().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        private static DateTime ParseDay(string? date)
        {
            return DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
                ? d.Date
                : AvailabilityCalculator.NowLocal().Date;
        }

        private static bool TryParseSlot(string? date, string? time, out DateTime day, out TimeSpan start)
        {
            start = default;
            return DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out day)
                && TimeSpan.TryParseExact(time, @"hh\:mm", CultureInfo.InvariantCulture, out start);
        }
        // ---------- Profile ----------

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (!TryGetUserId(out var userId)) return RedirectToAction("SignIn", "Home");

            var client = await _clients.GetClientByUser(userId);
            if (client == null)
            {
                TempData["unsuccessful"] = "We could not find your client profile.";
                return RedirectToAction(nameof(Dashboard));
            }

            return View("Profile", BuildProfile(client));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile([Bind(Prefix = "Profile")] ProfileForm profile)
        {
            if (!TryGetUserId(out var userId)) return RedirectToAction("SignIn", "Home");

            var client = await _clients.GetClientByUser(userId);
            if (client == null) return RedirectToAction(nameof(Dashboard));

            var phone = NormalizePhone(profile.PhoneNumber);
            if (phone == null)
                ModelState.AddModelError("Profile.PhoneNumber", "Enter a valid South African number, e.g. 071 123 4567.");

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _clients.UpdateClientProfile(userId, profile.FirstName.Trim(), profile.LastName.Trim(), phone!);

                    if (result == 1)
                    {
                        TempData["successful"] = "Your profile has been updated.";
                        return RedirectToAction(nameof(Profile));
                    }
                    if (result == -1)
                        ModelState.AddModelError("Profile.PhoneNumber", "This phone number is already used by another account.");
                    else
                        ModelState.AddModelError("", "We could not find your client profile.");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex);   // or ILogger
                    ModelState.AddModelError("", "Something went wrong while saving. Please try again.");
                }
            }

            // Show what the user typed, with the errors
            var vm = new ProfilePageViewModel { Profile = profile, Email = client.Email };
            return View("Profile", vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePassword([Bind(Prefix = "Password")] PasswordForm password)
        {
            if (!TryGetUserId(out var userId)) return RedirectToAction("SignIn", "Home");

            var client = await _clients.GetClientByUser(userId);
            if (client == null) return RedirectToAction(nameof(Dashboard));

            if (ModelState.IsValid && password.NewPassword == password.CurrentPassword)
                ModelState.AddModelError("Password.NewPassword", "Your new password must be different from the current one.");

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _clients.ChangePassword(userId, password.CurrentPassword, password.NewPassword);

                    if (result == 1)
                    {
                        TempData["successful"] = "Your password has been changed.";
                        return RedirectToAction(nameof(Profile));
                    }

                    ModelState.AddModelError("Password.CurrentPassword", "Your current password is incorrect.");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex);
                    ModelState.AddModelError("", "Something went wrong while changing your password. Please try again.");
                }
            }

            var vm = BuildProfile(client);   // password boxes are always cleared
            return View("Profile", vm);
        }

        private static ProfilePageViewModel BuildProfile(ClientInfo client)
        {
            return new ProfilePageViewModel
            {
                Email = client.Email,
                Profile = new ProfileForm
                {
                    FirstName = client.FirstName,
                    LastName = client.LastName,
                    PhoneNumber = DisplayPhone(client.PhoneNumber)
                }
            };
        }

        // +27711234567 -> 071 123 4567
        private static string DisplayPhone(string? phone)
        {
            var d = new string((phone ?? "").Where(char.IsDigit).ToArray());
            if (d.StartsWith("27")) d = "0" + d.Substring(2);
            return d.Length == 10 ? $"{d.Substring(0, 3)} {d.Substring(3, 3)} {d.Substring(6)}" : (phone ?? "");
        }

        // 071 123 4567, 0711234567, +27 71 123 4567  ->  +27711234567
        private static string? NormalizePhone(string? input)
        {
            var digits = new string((input ?? "").Where(char.IsDigit).ToArray());
            if (digits.StartsWith("27")) digits = digits.Substring(2);
            else if (digits.StartsWith("0")) digits = digits.Substring(1);
            return digits.Length == 9 ? "+27" + digits : null;
        }
        // ---------- History ----------

        [HttpGet]
        public async Task<IActionResult> History(string status = "All", string? search = null, int PageNumber = 1, int PageSize = 10)
        {
            if (!TryGetUserId(out var userId)) return RedirectToAction("SignIn", "Home");

            if (PageNumber < 1) PageNumber = 1;
            if (PageSize < 1 || PageSize > 50) PageSize = 10;
            if (status != "Completed" && status != "Cancelled" && status != "Past") status = "All";

            try
            {
                var viewModel = await _clients.GetClientHistory(userId, AvailabilityCalculator.NowLocal(), status, search, PageNumber, PageSize);
                return View("History", viewModel);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);   // or ILogger
                TempData["unsuccessful"] = "An error occurred while loading your history.";
                return View("History", new ViewModelClientHistory());
            }
        }
    }
}
