using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Controllers
{
    public class PaymentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult MakePayment()
        {
            return View();
        }

        public IActionResult Receipt()
        {
            return View();
        }

        public IActionResult Details()
        {
            return View();
        }
    }
}