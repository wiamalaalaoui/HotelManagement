using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Hotel.FrontOffice.Models;

namespace Hotel.FrontOffice.Data
{
    public class ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext(options)
    {
        public DbSet<Reservation> Reservations
        { get; set; } = default!;

        public DbSet<Chambre> Chambres
        { get; set; } = default!;

        public DbSet<TypeChambre> TypesChambres
        { get; set; } = default!;

        public DbSet<ImageChambre> ImagesChambres
        { get; set; } = default!;

        public DbSet<Tarif> Tarifs
        { get; set; } = default!;

        public DbSet<Employe> Employes
        { get; set; } = default!;

        public DbSet<Paiement> Paiements
        { get; set; } = default!;

        public DbSet<Alerte> Alertes
        { get; set; } = default!;

        public DbSet<Client> Clients
        { get; set; } = default!;

        protected override void OnModelCreating(
            ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // TRIGGERS SQL SERVER

            builder.Entity<Reservation>()
                .ToTable("Reservations", t =>
                    t.UseSqlOutputClause(false));

            builder.Entity<Paiement>()
                .ToTable("Paiements", t =>
                    t.UseSqlOutputClause(false));

            // RELATIONS

            builder.Entity<Chambre>()
                .HasOne<TypeChambre>()
                .WithMany()
                .HasForeignKey(c => c.IdTypeChambre)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ImageChambre>()
                .HasOne<Chambre>()
                .WithMany()
                .HasForeignKey(i => i.IdChambre)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Tarif>()
                .HasOne<TypeChambre>()
                .WithMany()
                .HasForeignKey(t => t.IdTypeChambre)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Paiement>()
                .HasOne<Reservation>()
                .WithMany()
                .HasForeignKey(p => p.IdReservation)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Alerte>()
                .HasOne<Reservation>()
                .WithMany()
                .HasForeignKey(a => a.IdReservation)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Client>()
                .HasOne<IdentityUser>()
                .WithOne()
                .HasForeignKey<Client>(
                    c => c.UtilisateurId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}