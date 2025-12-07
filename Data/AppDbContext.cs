using Microsoft.EntityFrameworkCore;

namespace PetCare.Data;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions options) : base(options){}
    
    public DbSet<Pet> Pets { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<ServiceType> ServiceTypes { get; set; }
}