using Barber.Data.Models.Domains;
using Barber.Data.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Repository
{
    public interface IAdminRepository
    {
        Task<IEnumerable<HairServiceFormViewModel>> GetAllServices();
        Task<ViewModelService> GetAllServiceData(int pageNumber, int pageSize);

        Task<ViewModelService> GetAllServiceData(int pageNumber, int pageSize, string? search = null);
        Task<ViewModelBarber> GetAllBarberData(int pageNumber, int pageSize, string? search = null);
        Task<int> AddBarber(BarberInfo barber);
        Task<BarberInfo?> GetBarberById(int id);
        Task<int> UpdateBarber(BarberInfo barber);   
        Task<int> DeleteBarber(int id);
        Task<HairService> GetServiceDetailsById(int serviceId);
        Task<int> AddService(HairService service);
        Task<int> UpdateService(HairService service);
        Task<int> DeleteService(int id);
        Task<IEnumerable<DayBooking>> GetDayBookings(DateTime date);
        Task<int> UpdateBookingStatus(int bookingId, string status);
        Task<ClientInfo?> FindClientByPhone(string phone);
        Task<ViewModelClients> GetAllClientData(int pageNumber, int pageSize, string? search, string status, string type);
        Task<int> SetClientActive(int? clientId, int? userId, bool isActive);   
        Task<int> DeleteClient(int? clientId, int? userId);
        Task<ReportViewModel> GetReport(DateTime from, DateTime to, DateTime prevFrom, DateTime prevTo);

        //Restore Deleted Barbers and Services
        Task<IEnumerable<DeletedBarber>> GetDeletedBarbers();
        Task<int> SoftDeleteBarber(int id);      
        Task<int> RestoreBarber(int id);         

        Task<IEnumerable<DeletedService>> GetDeletedServices();
        Task<int> SoftDeleteService(int id);     
        Task<int> RestoreService(int id);
        Task<int> PurgeBarber(int id);           
        Task<int> PurgeService(int id);
    }
}
