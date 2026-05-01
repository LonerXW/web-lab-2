using CarParkWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CarParkWebApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.Manufacturer)
                .WithMany(m => m.Cars)
                .HasForeignKey(c => c.ManufacturerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Manufacturer>().HasData(
                new Manufacturer { Id = 1, Name = "Toyota", Country = "Японія" },
                new Manufacturer { Id = 2, Name = "Ford", Country = "США" },
                new Manufacturer { Id = 3, Name = "Volkswagen", Country = "Німеччина" },
                new Manufacturer { Id = 4, Name = "Honda", Country = "Японія" },
                new Manufacturer { Id = 5, Name = "BMW", Country = "Німеччина" }
            );

            modelBuilder.Entity<Car>().HasData(
                new Car { Id = 1, Model = "Camry", Year = 2021, Price = 25000M, ManufacturerId = 1 },
                new Car { Id = 2, Model = "Mustang", Year = 2022, Price = 45000M, ManufacturerId = 2 },
                new Car { Id = 3, Model = "Golf", Year = 2020, Price = 22000M, ManufacturerId = 3 }
            );
        }
    }
}
