using CarBrandEX.Models;
using Microsoft.EntityFrameworkCore;

namespace CarBrandEX.Database
{
    public class Context:DbContext
    {
        public Context(DbContextOptions<Context> options) : base(  options) { }
        public DbSet<Brand>Brands { get; set; }
        public DbSet<Car>Cars { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<CarOwner> CarOwners { get; set; } 

    }
}
