using GarageManagementSystem.Models;
using GarageManagementSystem.Repositories;

namespace GarageManagementSystem.Services
{
    public class BillingService
    {
        BillingRepository repository = new BillingRepository();

        public List<Billing> GetAllBills()
        {
            return repository.GetAllBills();
        }

        public Billing  GetBillById(int id)
        {
            return repository.GetBillById(id);
        }

        public Billing GenerateBill(Billing bill)
        {
            return repository.GenerateBill(bill);
        }

        public Billing UpdateBill(Billing bill)
        {
            return repository.UpdateBill(bill);
        }

        public Billing DeleteBill(int id)
        {
            return repository.DeleteBill(id);
        }
    }
}