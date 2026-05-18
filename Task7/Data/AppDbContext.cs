using Microsoft.EntityFrameworkCore;
using Task7.Models;

namespace Task7.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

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

            modelBuilder.Entity<Component>()
                .Property(c => c.Code)
                .HasColumnType("char(10)");
                    
            modelBuilder.Entity<PCComponent>()
                .Property(pc => pc.ComponentCode)
                .HasColumnType("char(10)");

            modelBuilder.Entity<PCComponent>()
                .HasOne(pc => pc.PC)
                .WithMany(p => p.PCComponents)
                .HasForeignKey(pc => pc.PCId);

            modelBuilder.Entity<PCComponent>()
                .HasOne(pc => pc.Component)
                .WithMany(c => c.PCComponents)
                .HasForeignKey(pc => pc.ComponentCode);

            modelBuilder.Entity<Component>()
                .HasOne(c => c.ComponentManufacturer)
                .WithMany(m => m.Components)
                .HasForeignKey(c => c.ComponentManufacturersId);

            modelBuilder.Entity<Component>()
                .HasOne(c => c.ComponentType)
                .WithMany(t => t.Components)
                .HasForeignKey(c => c.ComponentTypesId);

            modelBuilder.Entity<ComponentType>().HasData(
                new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Central Processing Unit" },
                new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Processing Unit" },
                new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Random Access Memory" }
            );

            modelBuilder.Entity<ComponentManufacturer>().HasData(
                new ComponentManufacturer { Id = 1, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateTime(1969, 5, 1) },
                new ComponentManufacturer { Id = 2, Abbreviation = "NV", FullName = "NVIDIA Corporation", FoundationDate = new DateTime(1993, 4, 5) },
                new ComponentManufacturer { Id = 3, Abbreviation = "INT", FullName = "Intel Corporation", FoundationDate = new DateTime(1968, 7, 18) }
            );

            modelBuilder.Entity<PC>().HasData(
                new PC { Id = 1, Name = "Gaming Beast X", Weight = 12.5f, Warranty = 36, CreatedAt = DateTime.Parse("2026-05-08T09:00:00"), Stock = 5 }, 
                new PC { Id = 2, Name = "Office Mini Pro", Weight = 4.2f, Warranty = 24, CreatedAt = DateTime.Parse("2026-04-15T13:30:00"), Stock = 12 }, 
                new PC { Id = 3, Name = "Home Media Center", Weight = 6.0f, Warranty = 12, CreatedAt = DateTime.Parse("2026-05-18T10:00:00"), Stock = 20 }
            );

            modelBuilder.Entity<Component>().HasData(
                new Component { Code = "CPU-AMD-01", Name = "Ryzen 9 7950X", Description = "16-Core, 32-Thread Unlocked Desktop Processor", ComponentManufacturersId = 1, ComponentTypesId = 1 },
                new Component { Code = "GPU-NV-001", Name = "RTX 4090", Description = "24GB GDDR6X Graphics Card", ComponentManufacturersId = 2, ComponentTypesId = 2 },
                new Component { Code = "RAM-CR-001", Name = "32GB DDR5", Description = "2x16GB 6000MHz", ComponentManufacturersId = 3, ComponentTypesId = 3 }
            );

            modelBuilder.Entity<PCComponent>().HasData(
                new PCComponent { PCId = 1, ComponentCode = "CPU-AMD-01", Amount = 1 },
                new PCComponent { PCId = 1, ComponentCode = "GPU-NV-001", Amount = 1 },
                new PCComponent { PCId = 2, ComponentCode = "RAM-CR-001", Amount = 2 }
            );
        }
    }
}