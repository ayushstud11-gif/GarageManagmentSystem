using GarageManagementSystem.Models;
using GarageManagementSystem.Repositories;

namespace GarageManagementSystem.Interfaces
{
    public interface IVehicleRepository
    {
        IEnumerable<Vehicle> GetAll();

        Vehicle GetById(int id);

        void Add(Vehicle vehicle);

        void Update(Vehicle vehicle);

        void Delete(int id);

        void Save();
    }
}