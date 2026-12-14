using Barber.Data.Models.ViewModels;
using Barber.Data.Models.Domains;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Repository
{
    public interface IBookingRepository
    {
        Task<IEnumerable<HairServiceFormViewModel>> GetAllServices();
        Task<ViewModelService> GetAllServiceData(int pageNumber, int pageSize);
        Task<ViewModelBarber> GetAllBarberData(int pageNumber, int pageSize, string? search = null);
        Task<int> AddBarber(BarberInfo barber);
        Task<HairService> GetServiceDetailsById(int serviceId);
        Task<IEnumerable<BookedSlot>> GetBookedSlots(DateTime from, DateTime to);
        Task<BookingCreateResult> CreateBooking(BookingCreateRequest request);
        Task<BookingConfirmation?> GetBookingConfirmation(Guid reference);
        Task<BookingEmail?> GetBookingEmail(Guid bookingRef);
        Task<BookingEmail?> GetBookingEmailById(int bookingId);
        Task<AuthResult?> AuthenticateUserAsync(SignIn signin);

        //
        Task<int> RegisterUserAsync(CreateAccount model, string phone);
        Task<WelcomeEmail?> GetWelcomeEmail(int userId);
        Task<ResetTokenResult?> CreateResetTokenAsync(string email);
        Task<int> CheckResetTokenAsync(Guid token);
        //
        Task<OtpGenerated?> GenerateOTP(string userName);
        Task<OtpVerified?> VerifyOTP(string userName, string otp);
        Task<int> ResetPasswordAsync(Guid token, string newPassword);
        Task<DashboardViewModel> GetDashboard(DateTime now);

        // Client Code
        Task<ClientDashboardViewModel> GetClientDashboard(int userId, DateTime now);
        Task<ViewModelClientBookings> GetClientBookings(int userId, DateTime now, string filter, int pageNumber, int pageSize);
        Task<int> CancelClientBooking(int userId, int bookingId, DateTime now);   
        Task<ClientInfo?> GetClientByUser(int userId);
        Task<IEnumerable<BarberInfo>> GetActiveBarbers();
        Task<int> UpdateClientProfile(int userId, string firstName, string lastName, string phone);
        Task<int> ChangePassword(int userId, string currentPassword, string newPassword);
        Task<ViewModelClientHistory> GetClientHistory(int userId, DateTime now, string status, string? search, int pageNumber, int pageSize);
        //Home task bar
        Task<IEnumerable<HairService>> GetPricingServices();
        Task<IEnumerable<AboutBarber>> GetAboutBarbers();

    }
}
