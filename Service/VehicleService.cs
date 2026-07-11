using GarageManagementSystem.Interfaces;
using GarageManagementSystem.Models;

namespace GarageManagementSystem.Repositories
{
    public class VehicleRepository : IVehicleRepository
    {
        public IEnumerable<Vehicle> GetAll()
        {
            return new List<Vehicle>();
        }

        public Vehicle GetById(int id)
        {
            return new Vehicle();
        }

        public void Add(Vehicle vehicle)
        {
            // Add vehicle to database
        }

        public void Update(Vehicle vehicle)
        {
            // Update vehicle
        }

        public void Delete(int id)
        {
            // Delete vehicle
        }

        public void Save()
        {
            // Save changes
        }
    }
}