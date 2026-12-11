using Microsoft.EntityFrameworkCore;
using NZWalk.API.Models.Domain;

namespace NZWalk.API.Data
{
    public class NZWalksDbContext: DbContext
    {
        public NZWalksDbContext(DbContextOptions dbContextOptions): base(dbContextOptions)
        {
            
        }

        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet <Walk> Walks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data for difficulties 
            // Data as - Easy, Medium, Hard

            var difficulties = new List<Difficulty>()
            {
                new Difficulty()
                {
                    Id = Guid.Parse("b8bc5e08-d71c-4f41-8f29-ba464130325f"),
                    Name = "Easy"
                },
                 new Difficulty()
                {
                    Id = Guid.Parse("649dd209-0cb8-41b2-88d7-e460ffe31ce4"),
                    Name = "Medium"
                },
                  new Difficulty()
                {
                    Id = Guid.Parse("56c0a89c-f72f-40f4-ba03-3325b6655ee0"),
                    Name = "Hard"
                }
            };

            // Seed difficulties to the database 
            modelBuilder.Entity<Difficulty>().HasData(difficulties);

            // Seed data for regions 

            var regions = new List<Region>()
            {
                new Region()
                {
                    Id = Guid.Parse("304c4e1d-a75e-4422-910f-2091970315e3"),
                    Name = "Auckland",
                    Code = "AKL",
                    RegionImageUrl = "Auckland image"
                },
                new Region()
                {
                    Id = Guid.Parse("8fba4bba-a1ba-4c7e-b55d-d1c4134ae8aa"),
                    Name = "Northland",
                    Code = "NTL",
                    RegionImageUrl = "Northland Image"
                },
                new Region()
                {
                    Id = Guid.Parse("3dd7a27d-f057-4bfa-b70b-c0a6b139ed9d"),
                    Name = "Bay Of Plenty",
                    Code = "BOP",
                    RegionImageUrl = null
                },
                new Region()
                {
                    Id = Guid.Parse("fafacfe7-61e2-42a8-93f2-79283f27495e"),
                    Name = "Wellington",
                    Code = "WGN",
                    RegionImageUrl = "Wellington image"
                },
                new Region()
                {
                    Id = Guid.Parse("df65e660-314c-4c96-8899-a8650fc2e705"),
                    Name = "Nelson",
                    Code = "NSN",
                    RegionImageUrl = "Nelson image"
                },
                new Region()
                {
                    Id = Guid.Parse("30ee17fe-e5c0-4804-855e-0cb749d1c09c"),
                    Name = "Southland",
                    Code = "STL",
                    RegionImageUrl = "Southland image"
                },

            };

            modelBuilder.Entity<Region>().HasData(regions);
        }
    }
}
