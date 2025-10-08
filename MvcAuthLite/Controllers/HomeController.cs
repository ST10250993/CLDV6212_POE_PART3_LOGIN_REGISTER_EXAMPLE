using Microsoft.AspNetCore.Mvc;


namespace MvcAuthLite.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}