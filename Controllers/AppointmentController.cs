using Microsoft.AspNetCore.Mvc;
using PetCare.Data;
using PetCare.DTOs;
using PetCare.DTOs.Responses;
using PetCare.Repository.Interfaces;

namespace PetCare.Controllers;

[ApiController]
[Route("[controller]")]
public class AppointmentController: ControllerBase
{
    private readonly IAppointmentRepository _appointmentRepository;
    public AppointmentController(IAppointmentRepository appointmentRepository)
    {
        _appointmentRepository = appointmentRepository;
    }

    [HttpGet]
    public IActionResult GetAppointments()
    {
        try
        {
            var appointments = _appointmentRepository.GetAppointments();

            var appointmentDtos = appointments.Select(a => new AppointmentResponseDTO()
            {
             Id   =  a.Id,
             AppointmentDate = a.AppointmentDate,
             PetId =  a.PetId,
             ServiceTypeId = a.ServiceTypeId,
             Notes = a.Notes,
             ServiceType = a.ServiceType == null ? null : new ServiceTypeResponseDTO
             {
                 Name = a.ServiceType.Name,
                 Description = a.ServiceType.Description
             }
            }).ToList();
            
            return Ok(appointmentDtos);
        }
        catch (Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }

    [HttpGet("/by-pet/{petId:int}")]
    public IActionResult GetAppointmentsByPet(int petId)
    {
        try
        {
            var appointments = _appointmentRepository.GetAppointmentsByPet(petId);
            var appointmentDtos = appointments == null ? null : appointments.Select(a => new AppointmentResponseDTO()
            {
                Id   =  a.Id,
                AppointmentDate = a.AppointmentDate,
                PetId =  a.PetId,
                ServiceTypeId = a.ServiceTypeId,
                Notes = a.Notes,
                ServiceType = a.ServiceType == null ? null : new ServiceTypeResponseDTO
                {
                    Name = a.ServiceType.Name,
                    Description = a.ServiceType.Description
                }
            }).ToList();
            
            return Ok(appointmentDtos);
        }catch(Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }
   
   
    [HttpGet("{id:int}")]
    public IActionResult GetAppointmetById(int id){
        try
        {
            var appointment = _appointmentRepository.GetAppointmentById(id);
            
            if(appointment == null)
                return NotFound();
            var mappedAppointment = new AppointmentResponseDTO()
            {
                AppointmentDate = appointment.AppointmentDate,
                Notes = appointment.Notes,
                PetId = appointment.PetId,
                ServiceTypeId = appointment.ServiceTypeId,
                ServiceType = appointment.ServiceType == null ? null : new ServiceTypeResponseDTO
                {
                    Name = appointment.ServiceType.Name,
                    Description = appointment.ServiceType.Description
                }
            };


            return Ok(mappedAppointment);
        }catch(Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }
    
    
    [HttpPost]
    public IActionResult CreateAppointment(AppointmentDTO appointment)
    {
        try
        {
            var appointmentRequest = new Appointment()
            {
                AppointmentDate = appointment.AppointmentDate,
                Notes = appointment.Notes,
                PetId = appointment.PetId,
                ServiceTypeId = appointment.ServiceTypeId,
            };
            
            return Ok(_appointmentRepository.CreateAppointment(appointmentRequest));
            
        }
        catch (Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateAppointment(AppointmentDTO appointment, int id)
    {
        try
        {
            var updateAppointmentRequest = new Appointment()
            {
                AppointmentDate =  appointment.AppointmentDate,
                Notes = appointment.Notes,
                PetId = appointment.PetId,
                ServiceTypeId = appointment.ServiceTypeId,
                
                Id = id
            };
            
            return Ok(_appointmentRepository.UpdateAppointment(updateAppointmentRequest));
        }
        catch (Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }
    
    [HttpDelete("{id:int}")]
    public IActionResult DeleteAppointment(int id)
    {
        try
        {
            return Ok(_appointmentRepository.DeleteAppointment(id));
        }catch(Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }
}