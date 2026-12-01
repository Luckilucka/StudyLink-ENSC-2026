using StudyLink.Api.Models;

namespace StudyLink.Api.Dtos;

public class CreneauDto
{
    public int Id { get; set; }
    public string Matiere { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DateHeureDebut { get; set; }
    public int DureeMinutes { get; set; }
    public string Lieu { get; set; } = string.Empty;
    public string NomTuteur { get; set; } = string.Empty;
    public string PromoTuteur { get; set; } = string.Empty;
    public bool EstReserve { get; set; }

    public static CreneauDto FromModel(Creneau c) => new()
    {
        Id = c.Id,
        Matiere = c.Matiere,
        Description = c.Description,
        DateHeureDebut = c.DateHeureDebut,
        DureeMinutes = c.DureeMinutes,
        Lieu = c.Lieu,
        NomTuteur = c.Tuteur != null ? $"{c.Tuteur.Prenom} {c.Tuteur.Nom}" : "Tuteur ENSC",
        PromoTuteur = c.Tuteur?.Promo ?? string.Empty,
        EstReserve = c.EstReserve
    };
}

public class NouveauCreneauDto
{
    public string Matiere { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DateHeureDebut { get; set; }
    public int DureeMinutes { get; set; }
    public string Lieu { get; set; } = string.Empty;
    public int TuteurId { get; set; }
}