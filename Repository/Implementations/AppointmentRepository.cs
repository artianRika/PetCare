using Microsoft.EntityFrameworkCore;
using PetCare.Data;
using PetCare.Repository.Interfaces;

namespace PetCare.Repository.Implementations;

public class AppointmentRepository: IAppointmentRepository
{
    private readonly AppDbContext _dbContext;
    public AppointmentRepository(AppDbContext dbContext) => _dbContext = dbContext;
    
    public List<Appointment> GetAppointments()
    {
        var appointments = _dbContext.Appointments.Include(s => s.ServiceType).ToList();
        return appointments;
    }

    public Appointment? GetAppointmentById(int id)
    {
        var appointment = _dbContext.Appointments.Include(s => s.ServiceType).FirstOrDefault(a => a.Id == id);
        return appointment ?? null;
    }

    public List<Appointment>? GetAppointmentsByPet(int petId)
    {
        return _dbContext.Appointments.Where(a => a.PetId == petId).Include(s => s.ServiceType).ToList();
    }
    
    public string CreateAppointment(Appointment appointment)
    {
        _dbContext.Appointments.Add(appointment);
        _dbContext.SaveChanges();
        return "Appointment created successfully";
    }

    public string UpdateAppointment(Appointment appointment)
    {
        _dbContext.Appointments.Update(appointment);
        _dbContext.SaveChanges();
        return "Appointment updated successfully";
    }

    public string DeleteAppointment(int id)
    {
        var appointment = _dbContext.Appointments.Find(id);
        if (appointment == null) return "Appointment not found";
        _dbContext.Appointments.Remove(appointment);
        _dbContext.SaveChanges();
        return "Appointment deleted successfully";
    }
}