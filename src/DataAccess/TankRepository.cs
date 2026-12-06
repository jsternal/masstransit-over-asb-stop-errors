using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Sample.DataAccess
{
    public class TankRepository : ITankRepository
    {
        private readonly string _connectionString;

        public TankRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<TankRecord> GetAsync(int tankId)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("dbo.Tank_Get", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TankId", tankId);
                await connection.OpenAsync();
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (!await reader.ReadAsync())
                    {
                        return null;
                    }
                    return new TankRecord
                    {
                        TankId = reader.GetInt32(0),
                        SerialNumber = reader.GetString(1),
                        CapacityLitres = reader.GetDecimal(2),
                        SiteId = reader.GetInt32(3),
                        LastReadingUtc = reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5),
                    };
                }
            }
        }
    }
}
