using PetCare.Data;

namespace PetCare.Repository.Interfaces;

public interface IAppointmentRepository
{
    List<Appointment> GetAppointments();
    Appointment? GetAppointmentById(int id);
    
    List<Appointment>? GetAppointmentsByPet(int petId);
    
    string CreateAppointment(Appointment appointment);
    string UpdateAppointment(Appointment appointment);
    string DeleteAppointment(int id);
}