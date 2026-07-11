using GarageManagementSystem.Models;
using GarageManagementSystem.Repositories;
using GarageManagementSystem.Services;

namespace GarageManagementSystem.Services
{
    public class ReportService
    {
        ReportRepository repository = new ReportRepository();

        public GarageManagementSystem.Repositories.DashboardViewModel GetDashboardReport() =>
            repository.GetDashboardReport();
    }

    public class DashboardViewModel
    {
        public int TotalVehicles { get; internal set; }
    }
}