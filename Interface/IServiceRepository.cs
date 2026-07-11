using GarageManagementSystem.Models;

namespace GarageManagementSystem.Interfaces
{
    public interface IServiceRepository
    {
        List<Service> GetAllServices();
        Service GetServiceById(int id);
        Service AddService(Service service);
        Service UpdateService(Service service);
        Service DeleteService(int id);
    }
}