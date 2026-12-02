using Microsoft.EntityFrameworkCore;
using StudyLink.Api.Models;

namespace StudyLink.Api.Data;

public class StudyLinkContext : DbContext
{
    public StudyLinkContext(DbContextOptions<StudyLinkContext> options) : base(options) { }

    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Creneau> Creneaux => Set<Creneau>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Utilisateur>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}