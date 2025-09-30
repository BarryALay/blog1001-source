using PHPBridge.Shared.Model;

namespace PHPBridge.Engine
{
    internal static class API
    {
        public static WebApplication MapAPI(this WebApplication app)
        {
            var endPoints = app.MapGroup($"/{APIConstants.BOUNDARY}");

            endPoints.MapGet($"/{APIConstants.WEATHER}", ()  => GetWeatherForecasts());
            endPoints.MapGet($"/{APIConstants.COUNTER}", (ServerState state) => GetCounterData(state));
            endPoints.MapPost($"/{APIConstants.COUNTER}/{APIConstants.INCREMENT}", (ServerState state) => IncrementCounter(state));
            endPoints.MapPost($"/{APIConstants.COUNTER}/{APIConstants.DECREMENT}", (ServerState state) => DecrementCounter(state));

            return app;
        }

        private static WeatherForecast[] GetWeatherForecasts()
        {
            return
            [
                new WeatherForecast { Date = new DateOnly(2022, 1, 6), TemperatureC = 1, Summary = "Freezing" },
                new WeatherForecast { Date = new DateOnly(2022, 1, 7), TemperatureC = 14, Summary = "Bracing" },
                new WeatherForecast { Date = new DateOnly(2022, 1, 8), TemperatureC = -13, Summary = "Freezing" },
                new WeatherForecast { Date = new DateOnly(2022, 1, 9), TemperatureC = -16, Summary = "Balmy" },
                new WeatherForecast { Date = new DateOnly(2022, 1, 10), TemperatureC = -2, Summary = "Chilly" },
            ];
        }

        private static CounterData GetCounterData(ServerState state)
        {
            return new CounterData { Action = "none", Count = state.Counter };
        }

        private static CounterData IncrementCounter(ServerState state)
        {
            return new CounterData { Action = "increment", Count = state.IncrementCounter() };
        }

        private static CounterData DecrementCounter(ServerState state)
        {
            return new CounterData { Action = "decrement", Count = state.DecrementCounter() };
        }
    }
}
