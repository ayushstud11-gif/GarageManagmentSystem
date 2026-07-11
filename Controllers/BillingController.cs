using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Controllers
{
    public class BillingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GenerateBill()
        {
            return View();
        }

        public IActionResult Invoice()
        {
            return View();
        }

        public IActionResult PaymentHistory()
        {
            return View();
        }

        public IActionResult PrintBill()
        {
            return View();
        }
    }
}