using System.ComponentModel.DataAnnotations;
using GarageManagementSystem.Interfaces;
using GarageManagementSystem.Models;
using GarageManagementSystem.Services;
namespace GarageManagementSystem.Models
{
    public class Job
    {
        [Key]
        public int JobId { get; set; }

        public string MechanicName { get; set; }

        public string VehicleNumber { get; set; }

        public string Status { get; set; }
    }
}