
using GYMManagmentBLL.Services.Interfaces;
using GYMManagmentPLL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GYMManagmentPLL.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

       
        private readonly IAnaylticsService _analyticsSerivce;
        public HomeController(IAnaylticsService analyticsService)
        {
            _analyticsSerivce = analyticsService;
        }
        public IActionResult Index()
        {
            var data = _analyticsSerivce.GetAnalytics();  
            return View(data);
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Info()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
