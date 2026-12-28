using dotnet_business_api.Models.Business;
using dotnet_business_api.Models.Core;
using Microsoft.EntityFrameworkCore;

namespace dotnet_business_api.Data
{

    /// <summary>
    /// EF Core Unit-of-Work & Repository Context for Neon Serverless PostgreSQL (smart_parking_db).
    /// Maps shared core entities alongside dynamic pricing, payment, membership, and EV business tables.
    /// </summary>

    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        //Core Tables
        public DbSet<User> Users { get; set; }
        public DbSet<ParkingLocation> ParkingLocations { get; set; }
        public DbSet<ParkingSlot> ParkingSlots { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }

        //Business Module Tables
        public DbSet<PricingRule> PricingRules { get; set; }
        public DbSet<MembershipPlan> Memberships { get; set; }
        public DbSet<UserMembership> UserMemberships { get; set; }
        public DbSet<RewardTransaction> Rewards { get; set; }
        public DbSet<EvChargingStation> EvChargingStations { get; set; }
        public DbSet<EvReservation> EvReservations { get; set; }

    }
}
