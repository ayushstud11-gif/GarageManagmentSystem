using GarageManagementSystem.Interfaces;
using GarageManagementSystem.Models;

namespace GarageManagementSystem.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        public List<Inventory> GetAllInventory()
        {
            return new List<Inventory>();
        }

        public Inventory GetInventoryById(int id)
        {
            return new Inventory();
        }

        public Inventory AddInventory(Inventory inventory)
        {
            return inventory;
        }

        public Inventory UpdateInventory(Inventory inventory)
        {
            return inventory;
        }

        public Inventory DeleteInventory(int id)
        {
            return new Inventory();
        }
    }
}