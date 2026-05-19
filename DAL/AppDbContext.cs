using Microsoft.EntityFrameworkCore;
using Zad7_EF_Core.Models; 

namespace Zad7_EF_Core.DAL;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<PC> PCs { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

      
        modelBuilder.Entity<PCComponent>()
            .HasKey(pc => new { pc.PCId, pc.ComponentCode });

        // ComponentTypes (Typy komponentów)
        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Procesor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Karta Graficzna" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Pamięć Operacyjna" }
        );

        // ComponentManufacturers (Producenci)
        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer { Id = 1, Abbreviation = "INT", FullName = "Intel Corporation", FoundationDate = new DateOnly(1968, 7, 18) },
            new ComponentManufacturer { Id = 2, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateOnly(1969, 5, 1) },
            new ComponentManufacturer { Id = 3, Abbreviation = "NV", FullName = "Nvidia Corporation", FoundationDate = new DateOnly(1993, 4, 5) }
        );

        // Components (Komponenty - uwaga na limit 10 znaków dla Code!)
        modelBuilder.Entity<Component>().HasData(
            new Component { Code = "CPU-I9-001", Name = "Intel Core i9-13900K", Description = "Wydajny procesor do gier", ComponentManufacturersId = 1, ComponentTypesId = 1 },
            new Component { Code = "GPU-RTX409", Name = "Nvidia RTX 4090", Description = "Topowa karta graficzna", ComponentManufacturersId = 3, ComponentTypesId = 2 },
            new Component { Code = "RAM-32GB01", Name = "32GB DDR5", Description = "Szybka pamięć RAM", ComponentManufacturersId = 2, ComponentTypesId = 3 }
        );

        // PCs (Komputery - dane wzięte z przykładowych JSON-ów w zadaniu)
        modelBuilder.Entity<PC>().HasData(
            new PC { Id = 1, Name = "Gaming Beast X", Weight = 12.5f, Warranty = 36, CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0), Stock = 5 },
            new PC { Id = 2, Name = "Office Mini Pro", Weight = 4.2f, Warranty = 24, CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0), Stock = 12 },
            new PC { Id = 3, Name = "Home Station", Weight = 8.5f, Warranty = 24, CreatedAt = new DateTime(2026, 5, 10, 10, 0, 0), Stock = 3 }
        );

        // PCComponents (Połączenia / Zestawy)
        modelBuilder.Entity<PCComponent>().HasData(
            new PCComponent { PCId = 1, ComponentCode = "CPU-I9-001", Amount = 1 }, // Gaming Beast X -> 1x i9
            new PCComponent { PCId = 1, ComponentCode = "GPU-RTX409", Amount = 1 }, // Gaming Beast X -> 1x RTX 4090
            new PCComponent { PCId = 1, ComponentCode = "RAM-32GB01", Amount = 2 }, // Gaming Beast X -> 2x RAM
            
            new PCComponent { PCId = 2, ComponentCode = "CPU-I9-001", Amount = 1 }, // Office Mini -> 1x i9 (przykładowo)
            new PCComponent { PCId = 3, ComponentCode = "RAM-32GB01", Amount = 4 }  // Home Station -> 4x RAM
        );
    }
}