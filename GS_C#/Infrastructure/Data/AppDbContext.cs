using GS_C_.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GS_C_.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Farm> Farms { get; set; }
        public DbSet<Satellite> Satellites { get; set; }
        public DbSet<RemoteSensor> Sensors { get; set; }
        public DbSet<SensorReading> Readings { get; set; }
        public DbSet<Alert> Alerts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Fazenda
            modelBuilder.Entity<Farm>(e =>
            {
                e.ToTable("TB_FARM");
                e.HasKey(f => f.Id);
                e.Property(f => f.Id).ValueGeneratedOnAdd();
                e.Property(f => f.Name).IsRequired().HasMaxLength(100);
                e.Property(f => f.Owner).IsRequired().HasMaxLength(100);
                e.Property(f => f.Location).HasMaxLength(200);
                e.Property(f => f.RegisterDate).IsRequired();
            });

            // Satelite (herança de EquipamentoEspacial — tabela separada)
            modelBuilder.Entity<Satellite>(e =>
            {
                e.ToTable("TB_SATELLITE");
                e.HasKey(s => s.Id);
                e.Property(s => s.Id).ValueGeneratedOnAdd();
                e.Property(s => s.Name).IsRequired().HasMaxLength(100);
                e.Property(s => s.RegisterCode).IsRequired().HasMaxLength(50);
                e.Property(s => s.AltitudeKm).IsRequired();
                e.Property(s => s.OrbitType).HasConversion<string>();
                e.Property(l => l.Active).HasColumnType("Number(1)");
            });

            // SensorRemoto
            modelBuilder.Entity<RemoteSensor>(e =>
            {
                e.ToTable("TB_SENSOR");
                e.HasKey(s => s.Id);
                e.Property(s => s.Id).ValueGeneratedOnAdd();
                e.Property(s => s.Name).IsRequired().HasMaxLength(100);
                e.Property(s => s.RegisterCode).IsRequired().HasMaxLength(50);
                e.Property(s => s.SensorType).HasConversion<string>();
                e.HasOne<Satellite>()
                 .WithMany(s => s.Sensors)
                 .HasForeignKey(s => s.SatelliteId);
                e.Property(l => l.Active).HasColumnType("Number(1)");

            });

            // LeituraSensor
            modelBuilder.Entity<SensorReading>(e =>
            {
                e.ToTable("TB_READING");
                e.HasKey(l => l.Id);
                e.Property(l => l.Id).ValueGeneratedOnAdd();
                e.Property(l => l.Value).IsRequired();
                e.Property(l => l.Timestamp).IsRequired();
                e.HasOne<Farm>()
                 .WithMany(f => f.Readings)
                 .HasForeignKey(l => l.FarmId);
                e.Property(l => l.generatedAlert).HasColumnType("Number(1)");

            });

            // Alerta
            modelBuilder.Entity<Alert>(e =>
            {
                e.ToTable("TB_ALERT");
                e.HasKey(a => a.Id);
                e.Property(a => a.Id).ValueGeneratedOnAdd();
                e.Property(a => a.Message).IsRequired().HasMaxLength(500);
                e.Property(a => a.CreatedAt).IsRequired();
                e.HasOne<SensorReading>()
                 .WithMany()
                 .HasForeignKey(a => a.ReadingId);
                e.Property(l => l.isResolved).HasColumnType("Number(1)");
            });

        }
    }
}
