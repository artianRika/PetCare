using PetCare.Data;

namespace PetCare.Repository.Interfaces;

public interface IServiceTypeRepository
{
    List<ServiceType> GetServiceTypes();
    ServiceType GetServiceTypeById(int id);
    
    string CreateServiceType(ServiceType serviceType);
    string UpdateServiceType(ServiceType serviceType);
    string DeleteServiceType(int id);
}