using GameZone.Models;

namespace GameZone.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            
        }

        public DbSet<Game> Games { get; set; }

        public DbSet<Category> Categories { get; set; } 
        
        public DbSet<Device> Devices { get; set; }
        
        public DbSet<GameDevices> GameDevices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Default Categories 
            modelBuilder.Entity<Category>()
                .HasData(new Category[]
                {
                    new Category {Id = 1, Name = "Sports"},
                    new Category {Id = 2, Name = "Action"},
                    new Category {Id = 3, Name = "Adventure"},
                    new Category {Id = 4, Name = "Racing"},
                    new Category {Id = 5, Name = "Fighting"},
                    new Category {Id = 6, Name = "Film"}
                });

            // Seed Default Devices
            modelBuilder.Entity<Device>()
                .HasData(new Device[]
                {
                    new Device {Id = 1, Name = "PlaySration", Icone = "bi bi-PlaySration" },
                    new Device {Id = 2, Name = "xbox", Icone = "bi bi-xbox" },
                    new Device {Id = 3, Name = "Nintendo", Icone = "bi bi-nintendo-switch" },
                    new Device {Id = 4, Name = "PC", Icone = "bi bi-pc-display" },
                });

            // Composite key for GameDevices
            modelBuilder.Entity<GameDevices>()
                .HasKey(e => new { e.GameId, e.DeviceId });

            base.OnModelCreating(modelBuilder);
        }
    }
}
