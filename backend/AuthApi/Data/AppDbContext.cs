using AuthApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<StageOffer> StageOffers => Set<StageOffer>();
    public DbSet<Candidature> Candidatures => Set<Candidature>();
    public DbSet<Stagiaire> Stagiaires => Set<Stagiaire>();
    public DbSet<HistoriqueCandidature> HistoriqueCandidatures => Set<HistoriqueCandidature>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StageOffer>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.Titre).IsRequired();
            entity.Property(o => o.Departement).IsRequired();
            entity.Property(o => o.Description).IsRequired();
            entity.Property(o => o.Statut).HasDefaultValue("Publiée");
        });

        modelBuilder.Entity<Candidature>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nom).IsRequired();
            entity.Property(c => c.Prenom).IsRequired();
            entity.Property(c => c.Email).IsRequired();
            entity.Property(c => c.Statut).HasDefaultValue("En attente");

            entity.HasOne(c => c.StageOffer)
                  .WithMany()
                  .HasForeignKey(c => c.StageOfferId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Stagiaire>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Departement).IsRequired();
            entity.Property(s => s.Encadrant).IsRequired();

            entity.HasOne(s => s.Candidature)
                  .WithMany()
                  .HasForeignKey(s => s.CandidatureId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.StageOffer)
                  .WithMany()
                  .HasForeignKey(s => s.StageOfferId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HistoriqueCandidature>(entity =>
        {
            entity.HasKey(h => h.Id);
            entity.Property(h => h.Action).IsRequired();
            entity.Property(h => h.Utilisateur).IsRequired();

            entity.HasOne(h => h.Candidature)
                  .WithMany()
                  .HasForeignKey(h => h.CandidatureId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Données de démonstration pour tester le flux "candidature -> stagiaire" immédiatement
        var dateSeed = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<StageOffer>().HasData(new StageOffer
        {
            Id = 1,
            Titre = "Développeur Full-Stack Junior",
            Departement = "Direction Informatique",
            Description = "Participer au développement d'applications web internes, en binôme avec l'équipe technique.",
            TechnologiesRequises = "Vue.js, C#, PostgreSQL",
            DureeMois = 6,
            NiveauEtude = "Bac+4",
            NombrePostes = 2,
            Statut = "Publiée",
            DateCreation = dateSeed,
            CreePar = "admin@example.com"
        });

        modelBuilder.Entity<Candidature>().HasData(
            new Candidature
            {
                Id = 1,
                Nom = "Ben Salah",
                Prenom = "Yassine",
                Email = "yassine.bensalah@example.com",
                Telephone = "+216 20 123 456",
                StageOfferId = 1,
                Statut = "Acceptée",
                DateCandidature = dateSeed
            },
            new Candidature
            {
                Id = 2,
                Nom = "Trabelsi",
                Prenom = "Sarra",
                Email = "sarra.trabelsi@example.com",
                Telephone = "+216 22 987 654",
                StageOfferId = 1,
                Statut = "En attente",
                DateCandidature = dateSeed
            }
        );

        var dateSeedAction1 = dateSeed.AddHours(1);
        var dateSeedAction2 = dateSeed.AddHours(2);

        modelBuilder.Entity<HistoriqueCandidature>().HasData(
            new HistoriqueCandidature
            {
                Id = 1,
                CandidatureId = 1,
                Date = dateSeed,
                Action = "Création",
                Details = "Candidature déposée",
                Utilisateur = "yassine.bensalah@example.com"
            },
            new HistoriqueCandidature
            {
                Id = 2,
                CandidatureId = 1,
                Date = dateSeedAction1,
                Action = "Statut modifié",
                Details = "En attente -> Acceptée",
                Utilisateur = "admin@example.com"
            },
            new HistoriqueCandidature
            {
                Id = 3,
                CandidatureId = 2,
                Date = dateSeedAction2,
                Action = "Création",
                Details = "Candidature déposée",
                Utilisateur = "sarra.trabelsi@example.com"
            }
        );
    }
}
