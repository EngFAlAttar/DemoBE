using DemoBE.Repositories.DAL;

namespace DemoBE.Services.BLL
{
    public class WeatherForecastBLL
    {
        private  WeatherForecastDAL _wfDAL;

        public WeatherForecastBLL(WeatherForecastDAL wfDAL)
        {
            _wfDAL = wfDAL;
        }
        public IEnumerable<WeatherForecast> Get()
        {
            return _wfDAL.GetWeatherForecasts();
        }
    }
}
