using GarageManagementSystem.Repositories;
using GarageManagementSystem.Models;
using GarageManagementSystem.Interfaces;
namespace GarageManagementSystem.Interfaces
{
    public interface IPaymentRepository
    {
        List<Payment> GetAllPayments();
        Payment GetPaymentById(int id);
        Payment AddPayment(Payment payment);
        Payment UpdatePayment(Payment payment);
        Payment DeletePayment(int id);
    }
}
   