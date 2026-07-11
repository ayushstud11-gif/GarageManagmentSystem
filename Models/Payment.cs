using System.ComponentModel.DataAnnotations;

namespace GarageManagementSystem.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        public string CustomerName { get; set; }

        public decimal Amount { get; set; }

        public string PaymentMode { get; set; }

        public DateTime PaymentDate { get; set; }
    }
}