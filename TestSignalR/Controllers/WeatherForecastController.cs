using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TestSignalR.Message;

namespace TestSignalR.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class WeatherForecastController : Controller
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        private readonly IHubContext<PushMsgHub> _countHub;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, IHubContext<PushMsgHub> countHub)
        {
            _logger = logger;
            _countHub = countHub;
        }

        [HttpGet]
        [Route("GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpPost]
        [Route("GetMessage")]
        public async Task<string> GetMessage(string message, string id)
        {
            await _countHub.Clients.All.SendAsync("AddMsg", $"{id}£º{message}");
            return "ok";
        }
    }
}