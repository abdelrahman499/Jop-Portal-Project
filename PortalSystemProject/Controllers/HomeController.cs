using Microsoft.AspNetCore.Mvc;

namespace PortalSystemProject.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
