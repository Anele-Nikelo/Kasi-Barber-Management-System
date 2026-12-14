using Barber.Data.DataAccess;
using Barber.Data.Models.Domains;
using Barber.Data.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Barber.Data.Repository
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ISqlDataAccess _db;
        private const string ImageFolder = "images/services";

        public BookingRepository(ISqlDataAccess db)
        {
            _db = db;
        }
        public async Task<IEnumerable<HairServiceFormViewModel>> GetAllServices()
        {
            string query = "sp_ViewServicesBooking";
            return await _db.GetData<HairServiceFormViewModel, dynamic>(query, new { });
        }
        public async Task<ViewModelService> GetAllServiceData(int pageNumber, int pageSize)
        {
            const string query = "sp_ViewServices";
            var args = new { PageNumber = pageNumber, PageSize = pageSize };

            var (totalRecords, inactive, data) =
                await _db.GetMultipleData<int, int, HairService, dynamic>(query, args);

            return new ViewModelService
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords.FirstOrDefault(),
                CountInServices = inactive.FirstOrDefault(),
                Service = data
            };
        }
        //public async Task<HairService> GetServiceDetailsById(int serviceId)
        //{
        //    IEnumerable<HairService> result = await _db.GetData<HairService, dynamic>("sp_GetAServiceDetailsById", new { ServiceID = serviceId   });
        //    return result.FirstOrDefault();
        //}
        public async Task<HairService> GetServiceDetailsById(int serviceId)
        {
            IEnumerable<HairService> result = await _db.GetData<HairService, dynamic>(
                "sp_GetAServiceDetailsById",
                new { ServiceID = serviceId }
            );

            return result.FirstOrDefault();
        }
        public async Task<ViewModelBarber> GetAllBarberData(int pageNumber, int pageSize, string? search = null)
        {
            const string query = "sp_ViewBarbers";
            var args = new { PageNumber = pageNumber, PageSize = pageSize, Search = search };

            var (totalRecords, inactive, data) =
                await _db.GetMultipleData<int, int, BarberInfo, dynamic>(query, args);

            return new ViewModelBarber
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = search,
                TotalRecords = totalRecords.FirstOrDefault(),
                CountInactive = inactive.FirstOrDefault(),
                Barbers = data
            };
        }


        public async Task<int> AddBarber(BarberInfo b)
        {
            const string query = "sp_AddBarber";

            var result = await _db.GetData<int, dynamic>(query, new
            {
                b.FirstName,
                b.LastName,
                b.PhoneNumber,
                b.Email,
                b.Role,
                b.IsActive,
                b.ProfileImageUrl,
                b.UserID,
                b.Nickname
            });

            return result.FirstOrDefault();
        }
        public async Task<IEnumerable<BookedSlot>> GetBookedSlots(DateTime from, DateTime to)
        {
            return await _db.GetData<BookedSlot, dynamic>("sp_GetBookedSlots",
                new { FromDate = from.Date, ToDate = to.Date });
        }
        public async Task<BookingCreateResult> CreateBooking(BookingCreateRequest r)
        {
            var result = await _db.GetData<BookingCreateResult, dynamic>("sp_CreateBooking", new
            {
                r.FirstName,
                r.LastName,
                r.PhoneNumber,
                r.Email,
                r.MarketingOptIn,
                r.ServiceID,
                r.BarberID,
                r.AppointmentDate,
                r.AppointmentTime,
                r.IsDyeAdded,
                r.DyePrice,
                r.BookingNotes
            });

            return result.FirstOrDefault() ?? new BookingCreateResult { Code = 0 };
        }

        public async Task<BookingConfirmation?> GetBookingConfirmation(Guid reference)
        {
            var result = await _db.GetData<BookingConfirmation, dynamic>(
                "sp_GetBookingConfirmation", new { BookingRef = reference });
            return result.FirstOrDefault();
        }
        public async Task<int> AddService(HairService s)
        {
            var result = await _db.GetData<int, dynamic>("sp_AddService", new
            {
                s.ServiceName,
                s.ServiceType,
                s.Description,
                s.Price,
                s.DurationMinutes,
                s.ImageFileName,
                s.IsActive
            });
            return result.FirstOrDefault();
        }

        public async Task<int> UpdateService(HairService s)
        {
            var result = await _db.GetData<int, dynamic>("sp_UpdateService", new
            {
                s.ServiceID,
                s.ServiceName,
                s.ServiceType,
                s.Description,
                s.Price,
                s.DurationMinutes,
                s.ImageFileName,
                s.IsActive
            });
            return result.FirstOrDefault();
        }

        public async Task<int> DeleteService(int id)
        {
            var result = await _db.GetData<int, dynamic>("sp_DeleteService", new { ServiceID = id });
            return result.FirstOrDefault();
        }
        public async Task<BookingEmail?> GetBookingEmail(Guid bookingRef)
        {
            var result = await _db.GetData<BookingEmail, dynamic>("sp_BookingEmail", new { BookingRef = bookingRef });
            return result.FirstOrDefault();
        }

        public async Task<BookingEmail?> GetBookingEmailById(int bookingId)
        {
            var result = await _db.GetData<BookingEmail, dynamic>("sp_BookingEmail", new { BookingID = bookingId });
            return result.FirstOrDefault();
        }
        public async Task<AuthResult?> AuthenticateUserAsync(SignIn signin)
        {
            var rows = await _db.GetData<LoginRow, dynamic>("sp_LoginUser",
                new { Email = signin.Username.Trim(), Password = signin.Password });

            var user = rows.FirstOrDefault();
            if (user == null || user.UserID <= 0) return null;     // wrong email or password

            return new AuthResult { UserID = user.UserID, Role = user.UserRole, IsValid = 1 };
        }
        public async Task<int> RegisterUserAsync(CreateAccount model, string phone)
        {
            string query = "sp_RegisterUser";
            var result = await _db.GetData<int, dynamic>(query, new
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                PhoneNumber = phone,
                Email = model.Email.Trim(),
                Password = model.Password,
                UserRole = "Client"
            });
            return result.FirstOrDefault();      // new UserID, or -1 if the email already exists
        }

        public async Task<ResetTokenResult?> CreateResetTokenAsync(string email)
        {
            string query = "sp_CreateResetToken";
            var result = await _db.GetData<ResetTokenResult, dynamic>(query, new { Email = email.Trim() });
            return result.FirstOrDefault();
        }

        public async Task<int> CheckResetTokenAsync(Guid token)
        {
            string query = "sp_CheckResetToken";
            var result = await _db.GetData<int, dynamic>(query, new { Token = token });
            return result.FirstOrDefault();      // 1 = valid
        }

        public async Task<int> ResetPasswordAsync(Guid token, string newPassword)
        {
            string query = "sp_ResetPassword";
            var result = await _db.GetData<int, dynamic>(query, new { Token = token, NewPassword = newPassword });
            return result.FirstOrDefault();      // 1 = changed
        }
        public async Task<WelcomeEmail?> GetWelcomeEmail(int userId)
        {
            var result = await _db.GetData<WelcomeEmail, dynamic>("sp_WelcomeEmail", new { UserID = userId });
            return result.FirstOrDefault();
        }
        public async Task<OtpGenerated?> GenerateOTP(string userName)
        {
            string query = "sp_GenerateOTP";
            var result = await _db.GetData<OtpGenerated, dynamic>(query, new { Email = userName });
            return result.FirstOrDefault();
        }

        public async Task<OtpVerified?> VerifyOTP(string userName, string otp)
        {
            string query = "sp_VerifyOTP";
            var result = await _db.GetData<OtpVerified, dynamic>(query, new { Email = userName, Otp = otp });
            return result.FirstOrDefault();
        }
        public async Task<DashboardViewModel> GetDashboard(DateTime now)
        {
            var summary = await _db.GetData<DashboardSummary, dynamic>("sp_DashboardSummary", new { Now = now });
            var week = await _db.GetData<DashboardDay, dynamic>("sp_DashboardWeek", new { Now = now });
            var upcoming = await _db.GetData<UpcomingAppointment, dynamic>("sp_DashboardUpcoming", new { Now = now, Top = 8 });

            return new DashboardViewModel
            {
                Today = now.Date,
                Summary = summary.FirstOrDefault() ?? new DashboardSummary(),
                Week = week.ToList(),
                Upcoming = upcoming.ToList()
            };
        }
        //Client Code
        public async Task<ClientDashboardViewModel> GetClientDashboard(int userId, DateTime now)
        {
            var summary = await _db.GetData<ClientSummary, dynamic>("sp_ClientDashboardSummary",
                new { UserID = userId, Now = now });
            var upcoming = await _db.GetData<ClientAppointment, dynamic>("sp_ClientUpcoming",
                new { UserID = userId, Now = now, Top = 10 });

            var s = summary.FirstOrDefault();

            return new ClientDashboardViewModel
            {
                HasProfile = s != null,
                Summary = s ?? new ClientSummary(),
                Upcoming = upcoming.ToList()
            };
        }
        public async Task<ViewModelClientBookings> GetClientBookings(int userId, DateTime now, string filter, int pageNumber, int pageSize)
        {
            const string query = "sp_ClientBookings";
            var args = new { UserID = userId, Now = now, Filter = filter, PageNumber = pageNumber, PageSize = pageSize };

            var (total, upcoming, data) =
                await _db.GetMultipleData<int, int, ClientBookingRow, dynamic>(query, args);

            return new ViewModelClientBookings
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Filter = filter,
                TotalRecords = total.FirstOrDefault(),
                UpcomingCount = upcoming.FirstOrDefault(),
                Bookings = data
            };
        }

        public async Task<int> CancelClientBooking(int userId, int bookingId, DateTime now)
        {
            var result = await _db.GetData<int, dynamic>("sp_CancelClientBooking",
                new { UserID = userId, BookingID = bookingId, Now = now });
            return result.FirstOrDefault();
        }

        public async Task<ClientInfo?> GetClientByUser(int userId)
        {
            var result = await _db.GetData<ClientInfo, dynamic>("sp_GetClientByUser", new { UserID = userId });
            return result.FirstOrDefault();
        }

        public async Task<IEnumerable<BarberInfo>> GetActiveBarbers()
        {
            return await _db.GetData<BarberInfo, dynamic>("sp_ActiveBarbers", new { });
        }
        public async Task<int> UpdateClientProfile(int userId, string firstName, string lastName, string phone)
        {
            var result = await _db.GetData<int, dynamic>("sp_UpdateClientProfile",
                new { UserID = userId, FirstName = firstName, LastName = lastName, PhoneNumber = phone });
            return result.FirstOrDefault();
        }

        public async Task<int> ChangePassword(int userId, string currentPassword, string newPassword)
        {
            var result = await _db.GetData<int, dynamic>("sp_ChangePassword",
                new { UserID = userId, CurrentPassword = currentPassword, NewPassword = newPassword });
            return result.FirstOrDefault();
        }
        public async Task<ViewModelClientHistory> GetClientHistory(int userId, DateTime now, string status, string? search, int pageNumber, int pageSize)
        {
            const string query = "sp_ClientHistory";
            var args = new { UserID = userId, Now = now, Status = status, Search = search, PageNumber = pageNumber, PageSize = pageSize };

            var (total, summary, data) =
                await _db.GetMultipleData<int, ClientHistorySummary, ClientBookingRow, dynamic>(query, args);

            return new ViewModelClientHistory
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Status = status,
                Search = search,
                TotalRecords = total.FirstOrDefault(),
                Summary = summary.FirstOrDefault() ?? new ClientHistorySummary(),
                Bookings = data
            };
        }
        public async Task<IEnumerable<HairService>> GetPricingServices()
        {
            return await _db.GetData<HairService, dynamic>("sp_PricingServices", new { });
        }
        public async Task<IEnumerable<AboutBarber>> GetAboutBarbers()
        {
            return await _db.GetData<AboutBarber, dynamic>("sp_AboutBarbers", new { });
        }

    }
}
