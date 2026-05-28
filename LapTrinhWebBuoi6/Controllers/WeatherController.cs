using LapTrinhWebBuoi6.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;

namespace WeatherApp.Controllers
{
    public class WeatherController : Controller
    {
        private readonly IConfiguration _configuration;

        public WeatherController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string city)
        {
            string apiKey = _configuration["WeatherApi:ApiKey"];

            string url =
                $"https://api.weatherapi.com/v1/forecast.json?key={apiKey}&q={city}&days=5&lang=vi";

            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetStringAsync(url);

                JObject data = JObject.Parse(response);

                WeatherViewModel model = new WeatherViewModel();

                model.City =
                    data["location"]["name"].ToString();

                model.Temperature =
                    (double)data["current"]["temp_c"];

                model.Description =
                    data["current"]["condition"]["text"].ToString();

                model.Humidity =
                    (int)data["current"]["humidity"];

                model.WindSpeed =
                    (double)data["current"]["wind_kph"];

                model.Forecasts = new List<ForecastItem>();

                foreach (var item in data["forecast"]["forecastday"])
                {
                    model.Forecasts.Add(new ForecastItem
                    {
                        Date = item["date"].ToString(),

                        Temp =
                            (double)item["day"]["avgtemp_c"],

                        Description =
                            item["day"]["condition"]["text"].ToString()
                    });
                }

                return View(model);
            }
        }
    }
}