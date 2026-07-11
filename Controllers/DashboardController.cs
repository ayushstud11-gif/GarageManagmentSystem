using GarageManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalUsers = _context.Users.Count();
            ViewBag.TotalMechanics = _context.Users.Count(x => x.Role == "Mechanic");
            ViewBag.TotalCustomers = _context.Users.Count(x => x.Role == "Customer");
            //ViewBag.TotalVehicles = _context.Vehicles.Count();
            ViewBag.TotalServices = _context.Services.Count();

            //ViewBag.RecentAppointments = _context.Appointments
            //    .OrderByDescending(x => x.AppointmentDate)
            //    .Take(5)
            //    .ToList();

            return View();
        }
    }
}