using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Models;
namespace RoyalVilla_API.Data
{
    public class ApplicationDbContext(DbContextOptions options) : DbContext(options)
    {

        public DbSet<Villa> Villa { get; set; 
        
        }
        public DbSet<VillaAmenities> VillaAmenities { get; set; }
        public DbSet<User> users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Villa>().HasData(

                new Villa
                {
                    Id = 1,
                    Name = "Royal Villa",
                    Details = "This is the Royal Villa",
                    Rate = 200.0,
                    Sqft = 550,
                    Occupancy = 4,
                    ImageUrl = "",
                    CreatedDate = new DateTime(2027, 1, 16),
                    UpdatedDate = new DateTime(2027, 1, 15)
                },
                new Villa
                {
                    Id = 2,
                    Name = "Premium Pool Villa",
                    Details = "This is the Premium Pool Villa",
                    Rate = 300.0,
                    Sqft = 750,
                    Occupancy = 4,
                    ImageUrl = "",
                    CreatedDate = new DateTime(2024, 1, 12),
                    UpdatedDate = new DateTime(2024, 1, 15)
                }
            );
        }
        
    }
}
