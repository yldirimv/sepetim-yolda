using marketmvc.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace marketmvc.Controllers
{
    public class AnnouncementController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            HttpClient client = new HttpClient();
            var response = client.GetAsync("https://localhost:7041/api/Announcement/GetAnnouncements").Result;
            List<Announcements> announcements = JsonConvert.DeserializeObject<List<Announcements>>(response.Content.ReadAsStringAsync().Result);
            return View(announcements);
        }
    }
}
