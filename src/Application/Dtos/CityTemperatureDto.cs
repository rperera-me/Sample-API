namespace Application.Dtos
{
    public record CityTemperatureDto(
        int Id,
        string CityName,
        double TemperatureCelsius,
        DateTime RetrievedAt);
}
