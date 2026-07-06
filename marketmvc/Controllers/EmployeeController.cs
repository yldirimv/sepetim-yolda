using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using marketmvc.Models;
using System;
using System.Reflection;

namespace marketmvc.Controllers
{
    public class EmployeeController : Controller
    {
        // Çalışanları Listele
        [HttpGet]
        public IActionResult Index()
        {
            HttpClient client = new HttpClient();
            var response = client.GetAsync("https://localhost:7041/api/Employee/GetEmployees").Result;
            List<Employees> employees = JsonConvert.DeserializeObject<List<Employees>>(response.Content.ReadAsStringAsync().Result);
            return View(employees);
        }

        // Admin Giriş
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            HttpClient client = new HttpClient();
            var response = client.GetAsync("https://localhost:7041/api/Employee/GetEmployees").Result;
            List<Employees> employees = JsonConvert.DeserializeObject<List<Employees>>(response.Content.ReadAsStringAsync().Result);

            var employee = employees.FirstOrDefault(x =>
                x.EmployeeEmail == email &&
                x.EmployeePassword == password &&
                x.EmployeeRole == "Admin");

            if (employee != null)
            {
                HttpContext.Session.SetInt32("EmployeeId", employee.EmployeeId);
                HttpContext.Session.SetString("EmployeeName", employee.EmployeeName);
                HttpContext.Session.SetString("EmployeeRole", employee.EmployeeRole);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Hatalı giriş veya yetkiniz yok!";
            return View();
        }

        // Admin Çıkış
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
