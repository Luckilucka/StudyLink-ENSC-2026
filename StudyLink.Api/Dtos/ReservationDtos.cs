using StudyLink.Api.Models;

namespace StudyLink.Api.Dtos;

public class DemandeReservationDto
{
    public int TutoreId { get; set; }
}

public class AnnulationDto
{
    public string Motif { get; set; } = string.Empty;
}

public class ReservationDto
{
    public int Id { get; set; }
    public int CreneauId { get; set; }
    public string Matiere { get; set; } = string.Empty;
    public DateTime DateHeureDebut { get; set; }
    public int DureeMinutes { get; set; }
    public string Lieu { get; set; } = string.Empty;
    public string NomTuteur { get; set; } = string.Empty;
    public string NomTutore { get; set; } = string.Empty;
    public string Statut { get; set; } = string.Empty;
    public string? MotifAnnulation { get; set; }

    public static ReservationDto FromModel(Reservation r) => new()
    {
        Id = r.Id,
        CreneauId = r.CreneauId,
        Matiere = r.Creneau?.Matiere ?? string.Empty,
        DateHeureDebut = r.Creneau?.DateHeureDebut ?? DateTime.MinValue,
        DureeMinutes = r.Creneau?.DureeMinutes ?? 0,
        Lieu = r.Creneau?.Lieu ?? string.Empty,
        NomTuteur = r.Creneau?.Tuteur != null ? $"{r.Creneau.Tuteur.Prenom} {r.Creneau.Tuteur.Nom}" : string.Empty,
        NomTutore = r.Tutore != null ? $"{r.Tutore.Prenom} {r.Tutore.Nom}" : string.Empty,
        Statut = r.Statut,
        MotifAnnulation = r.MotifAnnulation
    };
}