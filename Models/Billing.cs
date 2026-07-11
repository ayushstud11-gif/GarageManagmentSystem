using System.ComponentModel.DataAnnotations;

namespace GarageManagementSystem.Models
{
    public class Billing
    {
        [Key]
        public int BillId { get; set; }

        public string CustomerName { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime BillDate { get; set; }
    }
}