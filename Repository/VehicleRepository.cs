using GarageManagementSystem.Interfaces;
using GarageManagementSystem.Models;
using GarageManagementSystem.Repositories;

namespace GarageManagementSystem.Interfaces
{
    public class VehicleRepository 
    {
        public List<Vehicle> GetAllVehicles()
        {
            return new List<Vehicle>();
        }

        public Vehicle GetVehicleById(int id)
        {
            return new Vehicle();
        }

        public Vehicle AddVehicle(Vehicle vehicle)
        {
            return vehicle;
        }

        public Vehicle UpdateVehicle(Vehicle vehicle)
        {
            return vehicle;
        }

        public Vehicle DeleteVehicle(int id)
        {
            return new Vehicle();
        }
    }
}