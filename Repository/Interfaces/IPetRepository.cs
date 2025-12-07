using PetCare.Data;

namespace PetCare.Repository.Interfaces;

public interface IPetRepository
{
    List<Pet> GetPets();
    Pet? GetPetById(int id);
    
    string CreatePet(Pet pet);
    string UpdatePet(Pet pet);
    string DeletePet(int id);

}