using Application.Dtos;

namespace Application.Interfaces
{
    public interface ICityTemperatureQueryHandler
    {
        Task<CityTemperatureDto> GetByIdAsync(int id);
        Task<List<CityTemperatureDto>> GetAllAsync(int page, int pageSize);
    }
}
