using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.DataAccess
{
    public interface ISqlDataAccess
    {
        Task<(IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>, IEnumerable<T6>, IEnumerable<T7>, IEnumerable<T8>)> GetMultipleData<T1, T2, T3, T4, T5, T6, T7, T8, P>(string spName, P parameters, string connectionId = "conn");

        Task<(IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>, IEnumerable<T6>, IEnumerable<T7>)> GetMultipleData<T1, T2, T3, T4, T5, T6, T7, P>(string spName, P parameters, string connectionId = "conn");
        Task<(IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>, IEnumerable<T6>)> GetMultipleData<T1, T2, T3, T4, T5, T6, P>(string spName, P parameters, string connectionId = "conn");
        Task<(IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>, IEnumerable<T5>)> GetMultipleData<T1, T2, T3, T4, T5, P>(string spName, P parameters, string connectionId = "conn");
        Task<(IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>, IEnumerable<T4>)> GetMultipleData<T1, T2, T3, T4, P>(string spName, P parameters, string connectionId = "conn");
        Task<(IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>)> GetMultipleData<T1, T2, T3, P>(string spName, P parameters, string connectionId = "conn");
        Task<(IEnumerable<T1>, IEnumerable<T2>)> GetMultipleData<T1, T2, P>(string spName, P parameters, string connectionId = "conn");
        Task<IEnumerable<T>> GetData<T, P>(string spName, P parameters, string connectionId = "conn");
        Task SaveData<T>(string spName, T parameters, string connectionId = "conn");
    }
}
