using marketmvc.Data;
using marketmvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    


    public async Task<IActionResult> Index()
    {
        var customerName = HttpContext.Session.GetString("CustomerName");
        if (customerName != null)
            return RedirectToAction("Index", "Product");

        ViewBag.ProductCount = await _context.Products.CountAsync();
        ViewBag.OrderCount = await _context.Orders.CountAsync();
        ViewBag.CustomerCount = await _context.Customers.CountAsync();

        HttpClient client = new HttpClient();

        var empResponse = client.GetAsync("https://localhost:7041/api/Employee/GetEmployees").Result;
        var employees = JsonConvert.DeserializeObject<List<Employees>>(empResponse.Content.ReadAsStringAsync().Result);
        ViewBag.EmployeeCount = employees.Count;

        var annResponse = client.GetAsync("https://localhost:7041/api/Announcement/GetAnnouncements").Result;
        var announcements = JsonConvert.DeserializeObject<List<Announcements>>(annResponse.Content.ReadAsStringAsync().Result);
        ViewBag.AnnouncementCount = announcements.Count;

        var marResponse = client.GetAsync("https://localhost:7041/api/Market/GetMarkets").Result;
        var markets = JsonConvert.DeserializeObject<List<Markets>>(marResponse.Content.ReadAsStringAsync().Result);
        ViewBag.MarketCount = markets.Count;

        return View();
    }
}