using GarageManagementSystem.Models;
using GarageManagementSystem.Interfaces;
namespace GarageManagementSystem.Repositories
{
    public class ReportRepository
    {
        public DashboardViewModel GetDashboardReport()
        {
            return new DashboardViewModel();
        }
    }

    public class DashboardViewModel
    {
    }
}
