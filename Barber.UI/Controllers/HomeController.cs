using Barber.Data.Models.Domains;
using Barber.Data.Models.ViewModels;
using Barber.Data.Repository;
using Barber.UI.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace Barber.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IBookingRepository _pm;


        public HomeController(IBookingRepository BookingRepository, IWebHostEnvironment env, IConfiguration config)
        {
            _env = env;
            _configuration = config;
            _pm = BookingRepository;

        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Fetch the services from the database
                var services = await _pm.GetAllServices();

                // Filter for active ones just in case
                var activeServices = services.Where(s => s.IsActive).ToList();

                // Pass the list to the view
                return View(activeServices);
            }
            catch
            {
                // If something fails, pass an empty list so the page doesn't crash
                return View(new List<HairServiceFormViewModel>());
            }
        }

        public IActionResult SignIn()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> AboutUs()
        {
            var vm = new AboutViewModel();

            try
            {
                vm.Barbers = (await _pm.GetAboutBarbers()).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);   // or ILogger
                TempData["unsuccessful"] = "We could not load our team right now.";
            }

            return View(vm);
        }
        [HttpGet]
        public IActionResult Location()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View(new ContactViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            try
            {
                // Send the email here with your own email service, using vm.Name, vm.Email, vm.Phone and vm.Message.
                await Task.CompletedTask;

                TempData["successful"] = "Thanks for your message. We will get back to you soon.";
                return RedirectToAction(nameof(Contact));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                TempData["unsuccessful"] = "Your message could not be sent. Please try again or call us.";
                return View(vm);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Pricing()
        {
            try
            {
                var services = await _pm.GetPricingServices();
                return View(services.ToList());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);   // or ILogger
                TempData["unsuccessful"] = "We could not load the prices right now.";
                return View(new List<HairService>());
            }
        }
        public IActionResult Service()
        {
            return View();
        }
        [HttpGet]
        public IActionResult SignIn(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new SignIn());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(SignIn signin, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(signin);
            }

            var result = await _pm.AuthenticateUserAsync(signin);

            if (result == null)
            {
                ModelState.AddModelError(string.Empty, "Incorrect username or password");
                return View(signin);
            }

            var model = new AuthenticatedResults
            {
                Success = result.IsValid,
                Role = result.Role,
                UserID = result.UserID
            };

            if (result.IsValid == 1)
            {
                // Create the login cookie. The UserID and Role are stored in it.
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, result.UserID.ToString()),
                    new Claim(ClaimTypes.Name, signin.Username.Trim()),
                    new Claim(ClaimTypes.Role, result.Role)
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity),
                    new AuthenticationProperties { IsPersistent = signin.RememberMe });

                // Go back to the page they originally asked for, if there was one
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                // Redirect based on the role
                switch (result.Role.ToLower())
                {
                    case "admin":
                        return RedirectToAction("Dashboard", "Admin");
                    default:
                        return RedirectToAction("Dashboard", "Client", new { UserID = result.UserID });
                }
            }
            return View(signin);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("SignIn");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPassword());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPassword forgotPassword)
        {
            if (!ModelState.IsValid)
            {
                return View(forgotPassword);
            }

            var userName = forgotPassword.UserName.Trim();
            var otp = await _pm.GenerateOTP(userName);

            // Send the email only if the user exists. The page is the same either way,
            // so nobody can find out which emails are registered.
            if (otp != null && otp.IsValid && !string.IsNullOrEmpty(otp.OTPNo))
            {
                SendOtpEmail(userName, otp.OTPNo);
            }

            return View("OTPForm", new OTPModel { UserName = userName });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OTPForm(OTPModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _pm.VerifyOTP(model.UserName, model.OTPNo);

            if (result == null || !result.IsValid || result.Token == null)
            {
                ModelState.AddModelError(string.Empty, "The OTP is incorrect or has expired.");
                model.OTPNo = "";
                return View(model);
            }

            // OTP is correct: the token proves it on the next step
            return View("NewPassword", new ResetPassword { Token = result.Token.Value });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NewPassword(ResetPassword reset)
        {
            if (!ModelState.IsValid)
            {
                return View(reset);
            }

            var done = await _pm.ResetPasswordAsync(reset.Token, reset.Password);

            if (done != 1)
            {
                TempData["unsuccessful"] = "Your session has expired. Please request a new OTP.";
                return RedirectToAction("ForgotPassword");
            }

            TempData["successful"] = "Password has been successfully changed. Please sign in.";
            return RedirectToAction("SignIn");
        }

        private bool SendOtpEmail(string toEmail, string otp)
        {
            var password = (_configuration["SmtpSettings:Password"] ?? "").Replace(" ", "");

            using var smtpClient = new SmtpClient(_configuration["SmtpSettings:Host"])
            {
                Port = int.Parse(_configuration["SmtpSettings:Port"]),
                EnableSsl = bool.Parse(_configuration["SmtpSettings:EnableSsl"]),
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_configuration["SmtpSettings:UserName"], password),
                Timeout = 15000
            };

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(_configuration["SmtpSettings:UserName"], "Kasi Barber"),
                Subject = "OTP",
                IsBodyHtml = true,
            };

            mailMessage.To.Add(toEmail);

            string emailBody = $@"
            <body>
                <p>Dear User</p>
                <p>To proceed with changing your password, please use the following One-Time Password (OTP):</p>
                <div style='font-size:24px;letter-spacing:4px;'><strong>{otp}</strong></div>
                <p>This OTP is valid for the next 10 minutes. If you did not request this, please ignore this email.</p>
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

        ////[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        ////public IActionResult Error()
        ////{
        ////    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        ////}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Logout()
        //{
        //    // Sign the user out
        //    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        //    // Redirect to the Signin page
        //    return RedirectToAction("Signin", "Home");
        //}

        [HttpGet]
        public IActionResult CreateAccount()
        {
            return View(new CreateAccount());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAccount(CreateAccount account)
        {
            // Phone: 071 123 4567, 0711234567 or +27 71 123 4567  ->  +27711234567
            var digits = new string((account.PhoneNumber ?? "").Where(char.IsDigit).ToArray());
            if (digits.StartsWith("27")) digits = digits.Substring(2);
            else if (digits.StartsWith("0")) digits = digits.Substring(1);

            if (digits.Length != 9)
                ModelState.AddModelError(nameof(account.PhoneNumber), "Enter a valid South African phone number, e.g. 071 123 4567.");

            if (!ModelState.IsValid)
            {
                return View(account);
            }

            try
            {
                var userId = await _pm.RegisterUserAsync(account, "+27" + digits);

                if (userId == -1)
                {
                    ModelState.AddModelError(string.Empty, "An account with this email already exists.");
                    return View(account);
                }

                // Welcome email (a failed email never undoes the account)
                try
                {
                    var welcome = await _pm.GetWelcomeEmail(userId);
                    if (welcome != null) SendWelcomeEmail(welcome);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex);
                }

                TempData["successful"] = "Account created. A welcome email is on its way. Please sign in.";
                return RedirectToAction("SignIn");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                ModelState.AddModelError(string.Empty, "Something went wrong while creating your account. Please try again.");
                return View(account);
            }
        }
        private bool SendWelcomeEmail(WelcomeEmail user)
        {
            if (user == null || string.IsNullOrWhiteSpace(user.Email)) return false;

            var password = (_configuration["SmtpSettings:Password"] ?? "").Replace(" ", "");

            using var smtpClient = new SmtpClient(_configuration["SmtpSettings:Host"])
            {
                Port = int.Parse(_configuration["SmtpSettings:Port"]),
                EnableSsl = bool.Parse(_configuration["SmtpSettings:EnableSsl"]),
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_configuration["SmtpSettings:UserName"], password),
                Timeout = 15000
            };

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(_configuration["SmtpSettings:UserName"], "Kasi Barber"),
                Subject = "Welcome to Kasi Barber",
                IsBodyHtml = true,
            };

            mailMessage.To.Add(user.Email);

            var name = string.IsNullOrWhiteSpace(user.FirstName) ? "there" : user.FirstName;
            var bookUrl = Url.Action("Book", "Booking", null, Request.Scheme);

            string emailBody = $@"
            <body>
                <p>Hi <strong>{WebUtility.HtmlEncode(name)}</strong>,</p>
                <p>Welcome to <strong>Kasi Barber</strong>! Your account has been created successfully.</p>
                <p><strong>Your account:</strong></p>
                <table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse; width: 60%;'>
                    <tr><td>Name</td><td>{WebUtility.HtmlEncode(user.FirstName)} {WebUtility.HtmlEncode(user.LastName)}</td></tr>
                    <tr><td>Email</td><td>{WebUtility.HtmlEncode(user.Email)}</td></tr>
                </table>
                <br>
                <p>You can now sign in and book your next haircut:</p>
                <p><a href='{bookUrl}'>Book an appointment</a></p>
                <p>If you did not create this account, please ignore this email.</p>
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
        private static string DisplayPhone(string? phone)
        {
            var d = new string((phone ?? "").Where(char.IsDigit).ToArray());
            if (d.StartsWith("27")) d = "0" + d.Substring(2);
            return d;   // e.g. 0711234567
        }
        [HttpGet]
        public async Task<IActionResult> Cut(int id)
        {
            try
            {
                var s = await _pm.GetServiceDetailsById(id);
                if (s == null || !s.IsActive) return NotFound();

                var vm = new ServiceDetailViewModel
                {
                    ServiceID = s.ServiceID,
                    ServiceName = s.ServiceName,
                    ServiceType = string.IsNullOrEmpty(s.ServiceType) ? "General" : s.ServiceType,
                    Description = s.Description,
                    Price = s.Price,
                    DurationMinutes = s.DurationMinutes,
                    ImageFileName = s.ImageFileName
                };

                return View("Cut", vm);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                return NotFound();
            }
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
