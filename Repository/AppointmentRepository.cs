using GarageManagementSystem.Models;
using GarageManagementSystem.Interfaces;
using GarageManagementSystem.Models;
namespace GarageManagementSystem.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        public List<Appointment> GetAllAppointments()
        {
            return new List<Appointment>();
        }

        public Appointment GetAppointmentById(int id)
        {
            return new Appointment();
        }

        public Appointment AddAppointment(Appointment appointment)
        {
            return appointment;
        }

        public Appointment UpdateAppointment(Appointment appointment)
        {
            return appointment;
        }

        public Appointment DeleteAppointment(int id)
        {
            return new Appointment();
        }
    }
}