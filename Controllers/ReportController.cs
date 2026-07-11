using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Controllers
{
    public class ReportController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult SalesReport()
        {
            return View();
        }

        public IActionResult AppointmentReport()
        {
            return View();
        }

        public IActionResult InventoryReport()
        {
            return View();
        }

        public IActionResult RevenueReport()
        {
            return View();
        }
    }
}