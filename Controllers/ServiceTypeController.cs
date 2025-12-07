using Microsoft.AspNetCore.Mvc;
using PetCare.Data;
using PetCare.DTOs;
using PetCare.Repository.Interfaces;

namespace PetCare.Controllers;

[ApiController]
[Route("[controller]")]
public class ServiceTypeController: ControllerBase
{
    private readonly IServiceTypeRepository _serviceTypeRepository;

    public ServiceTypeController(IServiceTypeRepository serviceTypeRepository) =>
        _serviceTypeRepository = serviceTypeRepository;

    [HttpGet]
    public IActionResult GetServiceTypes()
    {
        try
        {
            return Ok(_serviceTypeRepository.GetServiceTypes());
        }catch(Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }
    
    [HttpGet("{id:int}")]
    public IActionResult GetServiceTypeById(int id){
        try
        {
            var serviceType = _serviceTypeRepository.GetServiceTypeById(id);
            if(serviceType == null)
                return NotFound();

            var mappedServiceType = new ServiceTypeDTO()
            {
                Name = serviceType.Name,
                Description = serviceType.Description,
            };
            
            return Ok(mappedServiceType);
        }catch(Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }
    
    
    [HttpPost]
    public IActionResult CreateServiceType(ServiceTypeDTO serviceType)
    {
        try
        {
            var serviceTypeRequest = new ServiceType()
            {
                Name = serviceType.Name,
                Description = serviceType.Description,
            };
            
            return Ok(_serviceTypeRepository.CreateServiceType(serviceTypeRequest));
            
        }
        catch (Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateServiceType(ServiceTypeDTO pet, int id)
    {
        try
        {
            var updateServiceTypeRequest = new ServiceType()
            {
                Name = pet.Name,
                Description = pet.Description,
                
                Id = id
            };
            
            return Ok(_serviceTypeRepository.UpdateServiceType(updateServiceTypeRequest));
        }
        catch (Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }
    
    [HttpDelete("{id:int}")]
    public IActionResult DeleteServiceType(int id)
    {
        try
        {
            return Ok(_serviceTypeRepository.DeleteServiceType(id));
        }catch(Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }
}