using GarageManagementSystem.Models;
using GarageManagementSystem.Services;

namespace GarageManagementSystem.Repositories
{
    public interface IReportRepository
    {
        DashboardViewModel GetDashboardReport();

        List<Billing> GetSalesReport();

        List<Appointment> GetAppointmentReport();

        List<Job> GetJobReport();

        List<Inventory> GetInventoryReport();
    }
}