using GarageManagementSystem.Models;
using GarageManagementSystem.Repositories;

namespace GarageManagementSystem.Services
{
    public class AppointmentService
    {
        AppointmentRepository repository = new AppointmentRepository();

        public List<Appointment> GetAllAppointments()
        {
            return repository.GetAllAppointments();
        }

        public Appointment GetAppointmentById(int id)
        {
            return repository.GetAppointmentById(id);
        }

        public Appointment AddAppointment(Appointment appointment)
        {
            return repository.AddAppointment(appointment);
        }

        public Appointment UpdateAppointment(Appointment appointment)
        {
            return repository.UpdateAppointment(appointment);
        }

        public Appointment DeleteAppointment(int id)
        {
            return repository.DeleteAppointment(id);
        }
    }
}