using GarageManagementSystem.Interfaces;
using GarageManagementSystem.Models;

namespace GarageManagementSystem.Services
{
    public class PaymentService
    {
        private readonly IPaymentRepository _repository;

        public PaymentService(IPaymentRepository repository)
        {
            _repository = repository;
        }

        public List<Payment> GetAllPayments()
        {
            return _repository.GetAllPayments();
        }

        public Payment GetPaymentById(int id)
        {
            return _repository.GetPaymentById(id);
        }

        public Payment AddPayment(Payment payment)
        {
            return _repository.AddPayment(payment);
        }

        public Payment UpdatePayment(Payment payment)
        {
            return _repository.UpdatePayment(payment);
        }

        public Payment DeletePayment(int id)
        {
            return _repository.DeletePayment(id);
        }
    }
}