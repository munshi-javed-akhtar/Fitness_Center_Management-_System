using System.Data;
using System.Threading.Tasks;
using Dapper;

namespace FitnessCenter.Infrastructure.Data
{
    public static class DapperHelper
    {
        public static async Task<T> QuerySingleAsync<T>(IDbConnection conn, string sql, object? param = null, CommandType? commandType = null)
        {
            return await conn.QuerySingleAsync<T>(sql, param, commandType: commandType);
        }

        public static async Task<IEnumerable<T>> QueryAsync<T>(IDbConnection conn, string sql, object? param = null, CommandType? commandType = null)
        {
            return await conn.QueryAsync<T>(sql, param, commandType: commandType);
        }
    }
}
