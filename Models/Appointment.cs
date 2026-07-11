using System.ComponentModel.DataAnnotations;
using GarageManagementSystem.Interfaces;

namespace GarageManagementSystem.Models

{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        public string CustomerName { get; set; }

        public string VehicleNumber { get; set; }

        public string ServiceName { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string Status { get; set; }
    }
}