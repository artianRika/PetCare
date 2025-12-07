using Microsoft.EntityFrameworkCore;
using PetCare.Data;
using PetCare.Repository.Interfaces;

namespace PetCare.Repository.Implementations;

public class ServiceTypeRepository: IServiceTypeRepository
{
    private readonly AppDbContext _dbContext;
    public ServiceTypeRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public List<ServiceType> GetServiceTypes()
    {
        return _dbContext.ServiceTypes.ToList(); 
    }

    public ServiceType? GetServiceTypeById(int id)
    {
        var serviceType =  _dbContext.ServiceTypes.Find(id);
        return serviceType ?? null;
    }

    public string CreateServiceType(ServiceType serviceType)
    {
       
        _dbContext.ServiceTypes.Add(serviceType);
        _dbContext.SaveChanges();
        return "Service Type Successfully Added";
    }

    public string UpdateServiceType(ServiceType serviceType)
    {
        _dbContext.ServiceTypes.Update(serviceType);
        _dbContext.SaveChanges();
        return "Service Type Successfully Updated";
    }

    public string DeleteServiceType(int id)
    {
        var serviceType = _dbContext.ServiceTypes.Find(id);
        if (serviceType == null) return "Service Type Not Found";
        _dbContext.ServiceTypes.Remove(serviceType);
        _dbContext.SaveChanges();
        return "Service Type Successfully Deleted";
    }
}