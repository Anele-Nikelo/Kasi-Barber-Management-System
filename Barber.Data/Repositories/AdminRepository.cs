using Barber.Data.DataAccess;
using Barber.Data.Models.Domains;
using Barber.Data.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Repository
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ISqlDataAccess _db;
        private const string ImageFolder = "images/services";

        public AdminRepository(ISqlDataAccess db)
        {
            _db = db;
        }
        public async Task<IEnumerable<HairServiceFormViewModel>> GetAllServices()
        {
            string query = "sp_ViewServices";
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
        public async Task<BarberInfo?> GetBarberById(int id)
        {
            var result = await _db.GetData<BarberInfo, dynamic>("sp_GetBarberById", new { BarberID = id });
            return result.FirstOrDefault();
        }

        public async Task<int> UpdateBarber(BarberInfo b)
        {
            var result = await _db.GetData<int, dynamic>("sp_UpdateBarber", new
            {
                b.BarberID,
                b.FirstName,
                b.LastName,
                b.PhoneNumber,
                b.Email,
                b.Role,
                b.IsActive,
                b.ProfileImageUrl,
                b.Nickname
            });
            return result.FirstOrDefault();
        }
        public async Task<ViewModelService> GetAllServiceData(int pageNumber, int pageSize, string? search = null)
        {
            const string query = "sp_ViewServices";
            var args = new { PageNumber = pageNumber, PageSize = pageSize, Search = search };

            var (totalRecords, inactive, data) =
                await _db.GetMultipleData<int, int, HairService, dynamic>(query, args);

            return new ViewModelService
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = search,
                TotalRecords = totalRecords.FirstOrDefault(),
                CountInServices = inactive.FirstOrDefault(),
                Service = data
            };
        }
        public async Task<HairService?> GetServiceDetailsById(int serviceId)
        {
            var result = await _db.GetData<HairService, dynamic>("sp_GetServiceById", new { ServiceID = serviceId });
            return result.FirstOrDefault();
        }
        public async Task<int> DeleteBarber(int id)
        {
            var result = await _db.GetData<int, dynamic>("sp_DeleteBarber", new { BarberID = id });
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
                ServiceID = s.ServiceID,
                ServiceName = s.ServiceName,
                ServiceType = s.ServiceType,
                Description = s.Description,
                Price = s.Price,
                DurationMinutes = s.DurationMinutes,
                ImageFileName = s.ImageFileName,
                IsActive = s.IsActive
            });
            return result.FirstOrDefault();
        }

        public async Task<int> DeleteService(int id)
        {
            var result = await _db.GetData<int, dynamic>("sp_DeleteService", new { ServiceID = id });
            return result.FirstOrDefault();
        }
        public async Task<IEnumerable<DayBooking>> GetDayBookings(DateTime date)
        {
            return await _db.GetData<DayBooking, dynamic>("sp_GetDayBookings", new { BookingDate = date.Date });
        }

        public async Task<int> UpdateBookingStatus(int bookingId, string status)
        {
            var result = await _db.GetData<int, dynamic>("sp_UpdateBookingStatus",
                new { BookingID = bookingId, Status = status });
            return result.FirstOrDefault();
        }

        public async Task<ClientInfo?> FindClientByPhone(string phone)
        {
            var result = await _db.GetData<ClientInfo, dynamic>("sp_FindClientByPhone", new { PhoneNumber = phone });
            return result.FirstOrDefault();
        }
        public async Task<ViewModelClients> GetAllClientData(int pageNumber, int pageSize, string? search, string status, string type)
        {
            const string query = "sp_ViewClients";
            var args = new { PageNumber = pageNumber, PageSize = pageSize, Search = search, Status = status, Type = type };

            var (total, counts, data) =
                await _db.GetMultipleData<int, ClientCounts, ClientRow, dynamic>(query, args);

            return new ViewModelClients
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = search,
                Status = status,
                Type = type,
                TotalRecords = total.FirstOrDefault(),
                Counts = counts.FirstOrDefault() ?? new ClientCounts(),
                Clients = data
            };
        }

        public async Task<int> SetClientActive(int? clientId, int? userId, bool isActive)
        {
            var result = await _db.GetData<int, dynamic>("sp_SetClientActive",
                new { ClientID = clientId, UserID = userId, IsActive = isActive });
            return result.FirstOrDefault();
        }

        public async Task<int> DeleteClient(int? clientId, int? userId)
        {
            var result = await _db.GetData<int, dynamic>("sp_DeleteClient",
                new { ClientID = clientId, UserID = userId });
            return result.FirstOrDefault();
        }
        public async Task<ReportViewModel> GetReport(DateTime from, DateTime to, DateTime prevFrom, DateTime prevTo)
        {
            var summary = await _db.GetData<ReportSummary, dynamic>("sp_ReportSummary",
                new { From = from.Date, To = to.Date, PrevFrom = prevFrom.Date, PrevTo = prevTo.Date });
            var days = await _db.GetData<ReportDay, dynamic>("sp_ReportDaily", new { From = from.Date, To = to.Date });
            var barbers = await _db.GetData<ReportBarber, dynamic>("sp_ReportByBarber", new { From = from.Date, To = to.Date });
            var services = await _db.GetData<ReportService, dynamic>("sp_ReportByService", new { From = from.Date, To = to.Date });

            return new ReportViewModel
            {
                From = from.Date,
                To = to.Date,
                Summary = summary.FirstOrDefault() ?? new ReportSummary(),
                Days = days.ToList(),
                Barbers = barbers.ToList(),
                Services = services.ToList()
            };
        }
        // ---------- Barbers ----------
        public async Task<IEnumerable<DeletedBarber>> GetDeletedBarbers()
        {
            return await _db.GetData<DeletedBarber, dynamic>("sp_GetDeletedBarbers", new { });
        }

        public async Task<int> SoftDeleteBarber(int id)
        {
            var result = await _db.GetData<int, dynamic>("sp_SoftDeleteBarber", new { BarberID = id });
            return result.FirstOrDefault();
        }

        public async Task<int> RestoreBarber(int id)
        {
            var result = await _db.GetData<int, dynamic>("sp_RestoreBarber", new { BarberID = id });
            return result.FirstOrDefault();
        }
        public async Task<int> PurgeBarber(int id)
        {
            var result = await _db.GetData<int, dynamic>("sp_PurgeBarber", new { BarberID = id });
            return result.FirstOrDefault();
        }

        // ---------- Services ----------
        public async Task<IEnumerable<DeletedService>> GetDeletedServices()
        {
            return await _db.GetData<DeletedService, dynamic>("sp_GetDeletedServices", new { });
        }

        public async Task<int> SoftDeleteService(int id)
        {
            var result = await _db.GetData<int, dynamic>("sp_SoftDeleteService", new { ServiceID = id });
            return result.FirstOrDefault();
        }

        public async Task<int> RestoreService(int id)
        {
            var result = await _db.GetData<int, dynamic>("sp_RestoreService", new { ServiceID = id });
            return result.FirstOrDefault();
        }
        public async Task<int> PurgeService(int id)
        {
            var result = await _db.GetData<int, dynamic>("sp_PurgeService", new { ServiceID = id });
            return result.FirstOrDefault();
        }

    }
}
