using Domain.Entities;
using Domain.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Repositories
{
    public class CityTemperatureRepository : ICityTemperatureRepository
    {
        private readonly string _connectionString;

        public CityTemperatureRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("WeatherDb")
                ?? throw new InvalidOperationException("Connection string 'WeatherDb' is not configured.");
        }

        public async Task<CityTemperature?> GetByIdAsync(int id)
        {
            const string sql = "SELECT Id, CityName, TemperatureCelsius, RetrievedAt FROM dbo.CityTemps WHERE Id = @Id";

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            await using var reader = await command.ExecuteReaderAsync();
            return await reader.ReadAsync() ? Map(reader) : null;
        }

        public async Task<List<CityTemperature>> GetAllAsync(int skip, int take)
        {
            var results = new List<CityTemperature>();

            const string sql = """
            SELECT Id, CityName, TemperatureCelsius, RetrievedAt
            FROM dbo.CityTemps
            ORDER BY RetrievedAt DESC
            OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY
            """;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Skip", skip);
            command.Parameters.AddWithValue("@Take", take);
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync()) results.Add(Map(reader));
            return results;
        }

        public async Task AddAsync(CityTemperature record)
        {
            const string sql = """
            MERGE dbo.CityTemps AS target
            USING (SELECT @Id AS Id) AS source ON target.Id = source.Id
            WHEN NOT MATCHED THEN
                INSERT (Id, CityName, TemperatureCelsius, RetrievedAt)
                VALUES (@Id, @CityName, @TemperatureCelsius, @RetrievedAt);
            """;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", record.Id);
            command.Parameters.AddWithValue("@CityName", record.CityName);
            command.Parameters.AddWithValue("@TemperatureCelsius", record.TemperatureCelsius);
            command.Parameters.AddWithValue("@RetrievedAt", record.RetrievedAt);
            await command.ExecuteNonQueryAsync();
        }

        private static CityTemperature Map(SqlDataReader r) => new(
        id: r.GetInt32(r.GetOrdinal("Id")),
        cityName: r.GetString(r.GetOrdinal("CityName")),
        temperatureCelsius: r.GetDouble(r.GetOrdinal("TemperatureCelsius")),
        retrievedAt: r.GetDateTime(r.GetOrdinal("RetrievedAt")));
    }

}
