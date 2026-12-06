using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Sample.DataAccess
{
    public class TankReadingRepository : ITankReadingRepository
    {
        private readonly string _connectionString;

        public TankReadingRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<long> InsertAsync(TankReadingRecord reading)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("dbo.TankReading_Insert", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TankId", reading.TankId);
                command.Parameters.AddWithValue("@LevelLitres", reading.LevelLitres);
                command.Parameters.AddWithValue("@TakenUtc", reading.TakenUtc);
                command.Parameters.AddWithValue("@TakenBy", reading.TakenBy);
                await connection.OpenAsync();
                return (long)await command.ExecuteScalarAsync();
            }
        }

        public async Task<IReadOnlyList<TankReadingRecord>> ListByTankAsync(int tankId, int take)
        {
            var readings = new List<TankReadingRecord>();
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("dbo.TankReading_ListByTank", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TankId", tankId);
                command.Parameters.AddWithValue("@Take", take);
                await connection.OpenAsync();
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        readings.Add(new TankReadingRecord
                        {
                            TankReadingId = reader.GetInt64(0),
                            TankId = reader.GetInt32(1),
                            LevelLitres = reader.GetDecimal(2),
                            TakenUtc = reader.GetDateTime(3),
                            TakenBy = reader.GetString(4),
                        });
                    }
                }
            }
            return readings;
        }
    }
}
