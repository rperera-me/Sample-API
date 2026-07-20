namespace Infrastructure.ExternalServices
{
    public class OpenWeatherExternalApiMapResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public MainSection Main { get; set; } = new();
    }
    public class MainSection { public double Temp { get; set; } }
}
