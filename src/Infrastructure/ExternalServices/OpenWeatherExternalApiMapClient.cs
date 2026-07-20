using Application.Common.Exceptions;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Json;

namespace Infrastructure.ExternalServices
{
    public class OpenWeatherExternalApiMapClient(
        HttpClient httpClient,
        IOptions<OpenWeatherExternalApiMapOptions> options) : ICityTemperatureExternalApiClient
    {
        public async Task<CityTemperature> GetCurrentTempByCityIdAsync(int cityId)
        {
            var url = $"weather?id={cityId}&appid={options.Value.ApiKey}&units=metric";

            HttpResponseMessage response;
            try
            {
                response = await httpClient.GetAsync(url);
            }
            catch (HttpRequestException ex)
            {
                throw new ExternalApiException("Could not reach the weather provider.", ex);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
                throw new NotFoundException($"No city found with id {cityId}.");

            if (!response.IsSuccessStatusCode)
            {
                throw new ExternalApiException($"Weather provider returned {(int)response.StatusCode}.");
            }

            var payload = await response.Content.ReadFromJsonAsync<OpenWeatherExternalApiMapResponse>()
                ?? throw new ExternalApiException("Weather provider returned an empty response.");

            return new CityTemperature(payload.Id, payload.Name, payload.Main.Temp, DateTime.Now);
        }
    }
}
