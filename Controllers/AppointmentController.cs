using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Controllers
{
    public class AppointmentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult BookAppointment()
        {
            return View();
        }

        public IActionResult Edit()
        {
            return View();
        }

        public IActionResult Details()
        {
            return View();
        }

        public IActionResult Cancel()
        {
            return View();
        }
    }
}