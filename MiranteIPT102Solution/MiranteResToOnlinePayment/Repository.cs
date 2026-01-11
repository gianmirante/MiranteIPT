using Dapper;
using Microsoft.Data.SqlClient;
using MiranteResToOnlinePayment.Repository.Interface;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace MiranteClassRestoOnlinePayment
{
    public class Repository<T> : IRepository<T> 
    {
        public async Task<IEnumerable<T>> GetAllAsync(
            string connectionString,
            string storedProcName)
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryAsync<T>(
                storedProcName,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<T?> GetAsync(
            string connectionString,
            string storedProcName,
            object parameters)
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryFirstOrDefaultAsync<T>(
                storedProcName,
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> ExecuteAsync(
            string connectionString,
            string storedProcName,
            object parameters)
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.ExecuteAsync(
                storedProcName,
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertAsync(
            string connectionString,
            string storedProcName,
            object parameters)
        {
            return await ExecuteAsync(connectionString, storedProcName, parameters);
        }

        public async Task<int> UpdateAsync(
            string connectionString,
            string storedProcName,
            object parameters)
        {
            return await ExecuteAsync(connectionString, storedProcName, parameters);
        }

        public async Task<int> DeleteAsync(
            string connectionString,
            string storedProcName,
            object parameters)
        {
            return await ExecuteAsync(connectionString, storedProcName, parameters);
        }
    }
}
