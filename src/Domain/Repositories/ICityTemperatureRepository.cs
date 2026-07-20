using Domain.Entities;

namespace Domain.Repositories
{
    public interface ICityTemperatureRepository
    {
        Task<CityTemperature?> GetByIdAsync(int id);
        Task<List<CityTemperature>> GetAllAsync(int skip, int take);
        Task AddAsync(CityTemperature record);
    }
}
