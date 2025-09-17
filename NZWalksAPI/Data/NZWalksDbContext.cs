using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NZWalksDbContext : DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions):base(dbContextOptions)
        {
            
        }

        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }
        public DbSet<Image> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //seed data for Difficulties

            var difficulties = new List<Difficulty>()
            {
                new Difficulty {
                    Id= Guid.Parse("9972ef67-3598-44b4-9296-a9d25b665255"),
                    Name="Easy"
                },
                new Difficulty {
                    Id= Guid.Parse("255ac953-87d8-4433-b6e2-ab7ab3d5d5e8"),
                    Name="Medium"
                },
                new Difficulty {
                    Id= Guid.Parse("c37abd9c-b0d7-4e84-9bf7-09d69fffc758"),
                    Name="Hard"
                }
            };

            modelBuilder.Entity<Difficulty>().HasData(difficulties);

            //seed data for Regions

            var regions = new List<Region>()
            {
                new Region {
                    Id=Guid.Parse("a31066e8-c9fc-42c7-b0d5-65d5d0e77204"),
                    Name = "Auckland",
                    Code = "AKL",
                    RegionImageUrl = "https://en.wikipedia.org/wiki/Auckland#/media/File:Auckland_skyline_-_May_2024_(2).jpg"
                },
                new Region {
                    Id=Guid.Parse("54fa21af-2e4d-4eb5-ad4e-d77680ee11d5"),
                    Name = "Northland",
                    Code = "NTL",
                    RegionImageUrl = "https://en.wikipedia.org/wiki/File:Parua_Bay,_Northland,_New_Zealand,_4th._Dec._2010_-_Flickr_-_PhillipC.jpg"
                },
                new Region {
                    Id=Guid.Parse("e09836c2-5b32-41df-9c0b-3255b1900da2"),
                    Name = "Bay Of Plenty",
                    Code = "BOP",
                    RegionImageUrl = "https://en.wikipedia.org/wiki/Bay_of_Plenty#/media/File:White_Island_n.jpg"
                }
            };

            modelBuilder.Entity<Region>().HasData(regions);
        }
    }
}
