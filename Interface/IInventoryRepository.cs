using GarageManagementSystem.Models;

namespace GarageManagementSystem.Interfaces
{
    public interface IInventoryRepository
    {
        List<Inventory> GetAllInventory();

        Inventory GetInventoryById(int id);

        Inventory AddInventory(Inventory inventory);

        Inventory UpdateInventory(Inventory inventory);

        Inventory DeleteInventory(int id);
    }
}