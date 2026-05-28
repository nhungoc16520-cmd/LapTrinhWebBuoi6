using System.Collections.Generic;
namespace LapTrinhWebBuoi6.Models
{
    public class WeatherViewModel
    {
        public string City { get; set; }

        public double Temperature { get; set; }

        public string Description { get; set; }

        public int Humidity { get; set; }

        public double WindSpeed { get; set; }

        public List<ForecastItem> Forecasts { get; set; }
    }

    public class ForecastItem
    {
        public string Date { get; set; }

        public double Temp { get; set; }

        public string Description { get; set; }
    }
}
