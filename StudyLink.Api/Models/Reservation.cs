using StudyLink.Api.Exceptions;
namespace StudyLink.Api.Models;
public class Reservation
{
    public int Id { get; set; }
    public int CreneauId { get; set; }
    public Creneau Creneau { get; set; } = null!;
    public int TutoreId { get; set; } 
    public Utilisateur Tutore { get; set; }= null!;
    public string Statut { get; private set; } = "Confirmee";
    public string? MotifAnnulation { get; private set; }

    public void Annuler (string motif)
    {
        if (string.IsNullOrWhiteSpace(motif))
        throw new DomainValidationException("Un motif d'annulation est obligatoire.");

        if (Statut == "Annulee")
        throw new DomainValidationException("Cette réservation est déjà annulée.");

        Statut = "Annulee";
        MotifAnnulation = motif;
        Creneau?.Liberer();

    }
}