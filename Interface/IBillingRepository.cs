using GarageManagementSystem.Models;

namespace GarageManagementSystem.Interfaces
{
    public interface IBillingRepository
    {
        List<Billing> GetAllBills();

        Billing GetBillById(int id);

        Billing GenerateBill(Billing bill);

        Billing UpdateBill(Billing bill);

        Billing DeleteBill(int id);
    }
}