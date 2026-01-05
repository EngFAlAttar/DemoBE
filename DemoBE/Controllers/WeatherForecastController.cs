using DemoBE.Services.BLL;
using Microsoft.AspNetCore.Mvc;

namespace DemoBE.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly WeatherForecastBLL _wfBLL;
        public WeatherForecastController(WeatherForecastBLL wfBLL, ILogger<WeatherForecastController> logger)
        {
            _wfBLL = wfBLL;
        }

        private readonly ILogger<WeatherForecastController> _logger;


        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            IEnumerable<WeatherForecast> summaries = _wfBLL.Get();
            return summaries.ToArray();
        }
    }
}
