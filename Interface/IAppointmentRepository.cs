using GarageManagementSystem.Models;

namespace GarageManagementSystem.Interfaces
{
    public interface IAppointmentRepository
    {
        List<Appointment> GetAllAppointments();

        Appointment GetAppointmentById(int id);

        Appointment AddAppointment(Appointment appointment);

        Appointment UpdateAppointment(Appointment appointment);

        Appointment DeleteAppointment(int id);
    }
}