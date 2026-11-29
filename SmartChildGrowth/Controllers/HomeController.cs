using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmartChildGrowth.Models;

namespace SmartChildGrowth.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(string name, string email, string message)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
            {
                TempData["Error"] = "Please fill in your name, email, and message.";
                return Redirect(Url.Action("Index", "Home") + "#contact");
            }

            TempData["Success"] = $"Thank you, {name}! Your message has been received by our pediatric wellness support team.";
            return Redirect(Url.Action("Index", "Home") + "#contact");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
