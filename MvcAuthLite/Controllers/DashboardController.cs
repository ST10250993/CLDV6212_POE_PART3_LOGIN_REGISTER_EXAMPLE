using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace MvcAuthLite.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            // Example of reading from Session
            ViewBag.DisplayName = HttpContext.Session.GetString("DisplayName") ?? User.Identity?.Name;
            return View();
        }
    }
}