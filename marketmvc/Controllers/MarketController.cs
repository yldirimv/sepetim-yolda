using marketmvc.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace marketmvc.Controllers
{
    public class MarketController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            HttpClient client = new HttpClient();
            var response = client.GetAsync("https://localhost:7041/api/Market/GetMarkets").Result;
            List<Markets> markets = JsonConvert.DeserializeObject<List<Markets>>(response.Content.ReadAsStringAsync().Result);
            return View(markets);
        }
    }
}
