using GarageManagementSystem.Interfaces;
using GarageManagementSystem.Models;


namespace GarageManagementSystem.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        public List<Payment> GetAllPayments()
        {
            return new List<Payment>();
        }

        public Payment GetPaymentById(int id)
        {
            return new Payment();
        }

        public Payment AddPayment(Payment payment)
        {
            return payment;
        }

        public Payment UpdatePayment(Payment payment)
        {
            return payment;
        }

        public Payment DeletePayment(int id)
        {
            return new Payment();
        }
    }
}