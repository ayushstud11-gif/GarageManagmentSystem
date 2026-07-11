using Microsoft.AspNetCore.Mvc;

namespace GarageManagmentSystem.Controllers
{
    public class JobController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
