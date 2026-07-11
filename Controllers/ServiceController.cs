using GarageManagementSystem.Interfaces;
using GarageManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Controllers
{
    public class ServiceController : Controller
    {
        private readonly IServiceRepository _serviceRepository;

        public ServiceController(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        public IActionResult Index()
        {
            var services = _serviceRepository.GetAllServices();
            return View(services);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Service service)
        {
            if (!ModelState.IsValid)
            {
                return View(service);
            }

            try
            {
                _serviceRepository.AddService(service);
                TempData["Success"] = "Service Added Successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(service);
            }
        }
    }
}