namespace Domain.Entities
{
    public class CityTemperature
    {
        public int Id { get; }
        public string CityName { get; }
        public double TemperatureCelsius { get; }
        public DateTime RetrievedAt { get; }

        public CityTemperature(int id, string cityName, double temperatureCelsius, DateTime retrievedAt)
        {
            if (id <= 0) throw new ArgumentException("Id must be positive.", nameof(id));
            if (string.IsNullOrWhiteSpace(cityName)) throw new ArgumentException("City name is required.", nameof(cityName));

            Id = id;
            CityName = cityName;
            TemperatureCelsius = temperatureCelsius;
            RetrievedAt = retrievedAt;
        }
    }
}
