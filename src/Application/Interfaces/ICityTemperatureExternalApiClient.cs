using Domain.Entities;

namespace Application.Interfaces
{
    public interface ICityTemperatureExternalApiClient
    {
        Task<CityTemperature> GetCurrentTempByCityIdAsync(int cityId);
    }
}