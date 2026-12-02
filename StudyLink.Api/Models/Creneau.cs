using StudyLink.Api.Exceptions;
namespace StudyLink.Api.Models;
public class Creneau
{
    public int Id { get; set; }
    public string Matiere { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Lieu { get; set; } = string.Empty;
    public Utilisateur Tuteur { get; set; } = null!;
    public DateTime DateHeureDebut { get; set; }
    public DateTime DateHeureFin { get; set; }
    public int DureeMinutes { get; set; }
    public bool EstReserve { get; private set; }
    public int TuteurId { get; set; }

    public void Reserver()
    {
        if (!EstReserve)
        {
            EstReserve = true;
        }
        else
        {
            throw new DomainValidationException("Ce créneau est déjà réservé.");
        }
    }

    public void Liberer()
    {
        EstReserve = false;
    }
}