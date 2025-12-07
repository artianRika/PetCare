using Microsoft.AspNetCore.Mvc;
using PetCare.Data;
using PetCare.DTOs;
using PetCare.DTOs.Responses;
using PetCare.Repository.Interfaces;

namespace PetCare.Controllers;

[ApiController]
[Route("[controller]")]
public class PetsController: ControllerBase
{
    private readonly IPetRepository _petRepository;
    public PetsController(IPetRepository petRepository) => _petRepository = petRepository;

    [HttpGet]
    public IActionResult GetPets()
    {
        try
        {
            var pets = _petRepository.GetPets();

            var petDtos = pets.Select(p => new PetResponseDTO
            {
                Id = p.Id,
                Name = p.Name,
                Species = p.Species,
                Breed = p.Breed,
                DateOfBirth = p.DateOfBirth,
                OwnerName = p.OwnerName,
                OwnerPhone = p.OwnerPhone,
                Appointments = p.Appointments?.Select(a => new AppointmentDTO
                {
                    AppointmentDate = a.AppointmentDate,
                    ServiceTypeId = a.ServiceTypeId,
                    Notes = a.Notes,
                    PetId = a.PetId
                }).ToList()
            }).ToList();
            
            return Ok(petDtos);
        }catch(Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }

    [HttpGet("{id:int}")]
    public IActionResult GetPetById(int id){
        try
        {
            var pet = _petRepository.GetPetById(id);
            if(pet == null)
                return NotFound();

            var mappedPet = new PetResponseDTO()
            {
                Id = pet.Id,
                Name = pet.Name,
                Breed = pet.Breed,
                Species = pet.Species,
                DateOfBirth = pet.DateOfBirth,
                OwnerName = pet.OwnerName,
                OwnerPhone = pet.OwnerPhone,
                Appointments = pet.Appointments?.Select(a => new AppointmentDTO
                {
                    AppointmentDate = a.AppointmentDate,
                    ServiceTypeId = a.ServiceTypeId,
                    Notes = a.Notes,
                    PetId = a.PetId
                }).ToList()
            };
            
            return Ok(mappedPet);
        }catch(Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }

    [HttpPost]
    public IActionResult CreatePet(PetRequestDTO pet)
    {
        try
        {
            var petRequest = new Pet()
            {
                Name = pet.Name,
                Species = pet.Species,
                Breed = pet.Breed,
                DateOfBirth = pet.DateOfBirth,
                OwnerName =  pet.OwnerName,
                OwnerPhone =  pet.OwnerPhone,
            };
            
            return Ok(_petRepository.CreatePet(petRequest));
            
        }
        catch (Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdatePet(PetRequestDTO pet, int id)
    {
        try
        {
            var updatePetRequest = new Pet()
            {
                Name = pet.Name,
                Species = pet.Species,
                Breed = pet.Breed,
                DateOfBirth = pet.DateOfBirth,
                OwnerName = pet.OwnerName,
                OwnerPhone = pet.OwnerPhone,
                
                Id = id
            };
            
            return Ok(_petRepository.UpdatePet(updatePetRequest));
        }
        catch (Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeletePet(int id)
    {
        try
        {
            return Ok(_petRepository.DeletePet(id));
        }catch(Exception e)
        {
            return Conflict(Results.Problem(e.Message));
        }
    }
}