using PHPBridge.Shared.Model;
using System.Net.Http.Json;

namespace PHPBridge.Client.Services
{
    public class ServerRequestService(HttpClient httpClient)
    {
        readonly HttpClient client = httpClient;

        public async Task<WeatherForecast[]?> GetWeatherForecasts()
        {
            return await client.GetFromJsonAsync<WeatherForecast[]>($"{APIConstants.BOUNDARY}/{APIConstants.WEATHER}");
        }

        public async Task<CounterData?> GetCounterData()
        {
            return await client.GetFromJsonAsync<CounterData>($"{APIConstants.BOUNDARY}/{APIConstants.COUNTER}");
        }

        public async Task<CounterData?> IncrementCounter()
        {
            var response = await client.PostAsync($"{APIConstants.BOUNDARY}/{APIConstants.COUNTER}/{APIConstants.INCREMENT}", null);
            return await response.Content.ReadFromJsonAsync<CounterData>();
        }

        public async Task<CounterData?> DecrementCounter()
        {
            var response = await client.PostAsync($"{APIConstants.BOUNDARY}/{APIConstants.COUNTER}/{APIConstants.DECREMENT}", null);
            return await response.Content.ReadFromJsonAsync<CounterData>();
        }
    }
}
