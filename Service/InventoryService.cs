using GarageManagementSystem.Models;
using GarageManagementSystem.Repositories;

namespace GarageManagementSystem.Services
{
    public class InventoryService
    {
        InventoryRepository repository = new InventoryRepository();

        public List<Inventory> GetAllInventory()
        {
            return repository.GetAllInventory();
        }

        public Inventory GetInventoryById(int id)
        {
            return repository.GetInventoryById(id);
        }

        public Inventory AddInventory(Inventory inventory)
        {
            return repository.AddInventory(inventory);
        }

        public Inventory UpdateInventory(Inventory inventory)
        {
            return repository.UpdateInventory(inventory);
        }

        public Inventory DeleteInventory(int id)
        {
            return repository.DeleteInventory(id);
        }
    }
}