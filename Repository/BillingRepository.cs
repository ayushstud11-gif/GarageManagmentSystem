using GarageManagementSystem.Interfaces;
using GarageManagementSystem.Models;

namespace GarageManagementSystem.Repositories
{
    public class BillingRepository : IBillingRepository
    {
        public List<Billing> GetAllBills()
        {
            return new List<Billing>();
        }

        public Billing GetBillById(int id)
        {
            return new Billing();
        }

        public Billing GenerateBill(Billing bill)
        {
            return bill;
        }

        public Billing UpdateBill(Billing bill)
        {
            return bill;
        }

        public Billing DeleteBill(int id)
        {
            return new Billing();
        }
    }
}