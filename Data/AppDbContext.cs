using Microsoft.EntityFrameworkCore;
using GestionAgenceImmobiliere.Models;

namespace GestionAgenceImmobiliere.Data
{
    

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        :base(options) { }
        public DbSet<Locataire> Locataires {get; set;}
        public DbSet<Contrat> Contrats {get; set;}
        public DbSet<Bien> Biens {get; set;}
        public DbSet<Appartement> Appartements {get; set;}
        public DbSet<Studio> Studios {get; set;}
        public DbSet<Villa> Villas {get; set;}
        public DbSet<Paiement> Paiements {get; set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Bien>()
                .HasDiscriminator<string>("Type")
                .HasValue<Appartement>("Appartement")
                .HasValue<Studio>("Studio")
                .HasValue<Villa>("Villa");
        }
    }

}