using Microsoft.EntityFrameworkCore;
using PetCare.Data;
using PetCare.Repository.Interfaces;

namespace PetCare.Repository.Implementations;

public class PetRepository: IPetRepository
{
    private readonly AppDbContext _dbContext;
    public PetRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<Pet> GetPets()
    {
        return _dbContext.Pets
            .Include(p => p.Appointments)
            .ToList();
    }

    public Pet? GetPetById(int id)
    {
        var pet = _dbContext.Pets.Include(p => p.Appointments).FirstOrDefault(p => p.Id == id);
        return pet ?? null;
    }

    public string CreatePet(Pet pet)
    {
        _dbContext.Pets.Add(pet);
        _dbContext.SaveChanges();
        return "Pet Successfully Added";
    }

    public string UpdatePet(Pet pet)
    {
        _dbContext.Pets.Update(pet);
        _dbContext.SaveChanges();
        return "Pet Successfully Updated";
    }

    public string DeletePet(int id)
    {
        var pet = _dbContext.Pets.Find(id);
        if (pet == null) return "Pet Not Found";
        _dbContext.Pets.Remove(pet);
        _dbContext.SaveChanges();
        return "Pet Removed Successfully";
    }
}