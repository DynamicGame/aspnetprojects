using _09_WeatherApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace _09_WeatherApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly List<CityWeather> cities = new List<CityWeather>
        {
            new CityWeather
            {
            CityUniqueCode = "NYC",
                CityName = "New York City",
                DateAndTime = DateTime.Now,
                TemperatureFahrenheit = 75
            },
            new CityWeather
            {
            CityUniqueCode = "LA",
                CityName = "Los Angeles",
                DateAndTime = DateTime.Now,
                TemperatureFahrenheit = 85
            },
            new CityWeather
            {
            CityUniqueCode = "CHI",
                CityName = "Chicago",
                DateAndTime = DateTime.Now,
                TemperatureFahrenheit = 65
            }
    };

    [Route("/")]
        public IActionResult Index()
        {
            ViewBag.Title = "Weather App";
           
            return View(cities);
        }

        [Route("weather/{cityCode}")]
        public IActionResult City(string cityCode)
        {
            var city = cities.FirstOrDefault(city => city.CityUniqueCode == cityCode);
            if (city == null)
            {
                return NotFound();
            }

            ViewBag.Title = $"Weather for {city.CityName}";
            return View(city);
        }
    }
}
