using Application.Dtos;
using Application.Interfaces;
using Domain.Repositories;

namespace Application.QueryHandlers
{
    public class CityTemperatureQueryHandler(
        ICityTemperatureRepository repository,
        ICityTemperatureExternalApiClient apiClient) : ICityTemperatureQueryHandler
    {
        public async Task<CityTemperatureDto> GetByIdAsync(int id)
        {
            var cached = await repository.GetByIdAsync(id);
            if (cached is not null)
                return new CityTemperatureDto(cached.Id, cached.CityName, cached.TemperatureCelsius, cached.RetrievedAt);

            var fetched = await apiClient.GetCurrentTempByCityIdAsync(id);
            await repository.AddAsync(fetched);
            return new CityTemperatureDto(fetched.Id, fetched.CityName, fetched.TemperatureCelsius, fetched.RetrievedAt);
        }

        public async Task<List<CityTemperatureDto>> GetAllAsync(int page, int pageSize)
        {
            var skip = (page - 1) * pageSize;
            var records = await repository.GetAllAsync(skip, pageSize);
            return records
                .Select(r => new CityTemperatureDto(r.Id, r.CityName, r.TemperatureCelsius, r.RetrievedAt))
                .ToList();
        }
    }
}
