using Microsoft.EntityFrameworkCore;

namespace assessmentonAPI.Models
{
    public class context : DbContext
    {
        public context() { }

        public context(DbContextOptions<context> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        public DbSet<Area> areas { get; set; }

        public DbSet<Facility> Facilities { get; set; }
        
        public DbSet<PG> pgs { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer("data source = YASH_MALLADI; database = pgs; integrated security = true; trustservercertificate = true;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Area>().ToTable("Areas");
            modelBuilder.Entity<PG>().ToTable("PGs");
            modelBuilder.Entity<Facility>().ToTable("Facilities");


            modelBuilder.Entity<Area>()
                .HasMany(a => a.PGs)
                .WithOne(p => p.Area)
                .HasForeignKey(p => p.AreaId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<PG>()
                .HasMany(p => p.Facilities)
                .WithOne(f => f.PG)
                .HasForeignKey(f => f.PGId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Area>().HasData(
                new Area { AreaId = 1, AreaName = "Koramangala", City = "Bengaluru", State = "Karnataka", Pincode = "560034"},
                new Area { AreaId = 2, AreaName = "Madhapur", City = "Hyderabad", State = "Telangana", Pincode = "500081" });

            modelBuilder.Entity<PG>().HasData(
                new PG { PGId = 1, PGName = "Sunrise PG", Address = "12, Koramangala 5th Block", Rent = 8000, AvailableFrom = new DateTime(2025, 9, 1), AreaId = 1 },
                new PG { PGId = 2, PGName = "Comfort Stay", Address = "45, Madhapur Road", Rent = 7000, AvailableFrom = new DateTime(2025, 10, 15), AreaId = 2 });


            modelBuilder.Entity<Facility>().HasData(
               new Facility { FacilityId = 1, FacilityName = "WiFi", Description = "High speed internet", IsAvailable = true, PGId = 1 },
               new Facility { FacilityId = 2, FacilityName = "Parking", Description = "Two-wheeler parking", IsAvailable = true, PGId = 1 },
               new Facility { FacilityId = 3, FacilityName = "Laundry", Description = "Washing machine available", IsAvailable = true,PGId = 2 },
               new Facility { FacilityId = 4, FacilityName = "CCTV", Description = "24/7 Security", IsAvailable = true,PGId = 2 });

            modelBuilder.Entity<User>().HasData(
                new User { UserId = "U001", UserName = "AdminMaster", Email = "admin@pgportal.com", PasswordHash = "hashed123", Role = "Admin" },
                new User { UserId = "U002", UserName = "OwnerRaj", Email = "owner@pgportal.com", PasswordHash = "hashed456", Role = "Owner" },
                new User { UserId = "U003", UserName = "TenantMeera", Email = "tenant@pgportal.com", PasswordHash = "hashed789", Role = "Tenant" }
        );
        }
    }
}
