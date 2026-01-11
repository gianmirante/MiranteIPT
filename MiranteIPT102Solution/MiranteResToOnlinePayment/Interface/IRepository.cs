using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiranteResToOnlinePayment.Repository.Interface
{
    public interface IRepository<T> 
    {
        Task<IEnumerable<T>> GetAllAsync(
            string connectionString,
            string sql);

        Task<T?> GetAsync(
            string connectionString,
            string sql,
            object parameters);

        Task<int> ExecuteAsync(
            string connectionString,
            string sql,
            object parameters);

        Task<int> InsertAsync(
            string connectionString,
            string sql,
            object parameters);

        Task<int> UpdateAsync(
            string connectionString,
            string sql,
            object parameters);

        Task<int> DeleteAsync(
            string connectionString,
            string sql,
            object parameters);
    }
}
