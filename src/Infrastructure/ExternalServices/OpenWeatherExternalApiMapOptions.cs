namespace Infrastructure.ExternalServices
{
    public class OpenWeatherExternalApiMapOptions
    {
        public string BaseUrl { get; set; } = "https://api.openweathermap.org/data/2.5/";
        public string ApiKey { get; set; } = string.Empty;
    }
}
