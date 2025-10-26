using Microsoft.AspNetCore.Mvc;

namespace PortalSystemProject.Areas.admin.Controllers
{
    public class SettingsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
