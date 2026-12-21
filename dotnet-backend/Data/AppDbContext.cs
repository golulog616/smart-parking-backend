using dotnet_business_api.Models.Business;
using dotnet_business_api.Models.Core;
using Microsoft.EntityFrameworkCore;

namespace dotnet_business_api.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<ParkingLocation> ParkingLocations { get; set; }
        public DbSet<ParkingSlot> ParkingSlots { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }

        public DbSet<PricingRule> PricingRules { get; set; }
    }
}
