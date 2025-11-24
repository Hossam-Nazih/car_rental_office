using Microsoft.EntityFrameworkCore;
using CarRentalFrontOffice.Models;

namespace CarRentalFrontOffice.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }
        
        public DbSet<Client> Clients { get; set; }
        public DbSet<Vehicule> Vehicules { get; set; }
        public DbSet<TypeVehicule> TypeVehicules { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Paiement> Paiements { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Client
            modelBuilder.Entity<Client>(entity =>
            {
                entity.HasKey(e => e.ClientId);
                entity.Property(e => e.Email).IsRequired();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.DateInscription).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
            });
            
            // Vehicule
            modelBuilder.Entity<Vehicule>(entity =>
            {
                entity.HasKey(e => e.VehiculeId);
                entity.Property(e => e.TarifJournalier).HasColumnType("decimal(18,2)");
                entity.HasIndex(e => e.Immatriculation).IsUnique();
                
                entity.HasOne(e => e.TypeVehicule)
                    .WithMany(t => t.Vehicules)
                    .HasForeignKey(e => e.TypeVehiculeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            
            // Location
            modelBuilder.Entity<Location>(entity =>
            {
                entity.HasKey(e => e.LocationId);
                entity.Property(e => e.MontantTotal).HasColumnType("decimal(18,2)");
                entity.Property(e => e.DateDemande).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
                
                entity.HasOne(e => e.Client)
                    .WithMany(c => c.Locations)
                    .HasForeignKey(e => e.ClientId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasOne(e => e.Vehicule)
                    .WithMany(v => v.Locations)
                    .HasForeignKey(e => e.VehiculeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            
            // Paiement
            modelBuilder.Entity<Paiement>(entity =>
            {
                entity.HasKey(e => e.PaiementId);
                entity.Property(e => e.Montant).HasColumnType("decimal(18,2)");
                
                entity.HasOne(e => e.Location)
                    .WithOne(l => l.Paiement)
                    .HasForeignKey<Paiement>(e => e.LocationId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}