using Microsoft.EntityFrameworkCore ;
using EmployeeAPI.Models ;

namespace EmployeeAPI.Data ;
public class AppDbContext : DbContext
{
    public AppDbContext(   DbContextOptions<AppDbContext> options ) : base(options)
    {}
    public DbSet<Employee> Employees => Set<Employee>() ;
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
            modelBuilder.Entity<Employee>(entity  =>
            {
                entity.HasKey (e => e.Id) ; 
                entity.Property(e => e.Name ).HasMaxLength(100).IsRequired() ;  
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Email).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Department).HasMaxLength(100).IsRequired() ;
                entity.Property(e =>  e.Salary).HasPrecision(10, 2) ;  
                        }) ;
    }
}