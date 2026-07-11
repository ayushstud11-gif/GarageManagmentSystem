using GarageManagementSystem.Models;
using GarageManagementSystem.Services;
using GarageManagementSystem.Interfaces;

namespace GarageManagementSystem.Services
{
    public class DashboardService
    {
        public DashboardViewModel GetDashboard()
        {
            return new DashboardViewModel { };
            //{
            //    TotalCustomers = 120,
            //    TotalVehicles = 80,
            //    TotalAppointments = 45,
            //    PendingJobs = 8,
            //    TotalRevenue = 350000

            //};
        }
    }
}