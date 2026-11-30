public class Reservation
{
    public int Id { get; set; }
    public int CreneauId { get; set; }
    public Creneau Creneau { get; set; }
    public int TutoreId { get; set; } 
    public Utilisateur Tutore { get; set; }
    public string Statut { get; private set; } = "Confirmee";
    public string? MotifAnnulation { get; private set; }

    public void Annuler (string motif)
    {
        if (string.IsNullOrWhiteSpace(motif))
        throw new DomainValidationExcept("Un motif d'annulation est obligatoire.");

        if (Statut == "Annulee")
        throw new DomainValidationException("Cette réservation est déjà annulée.");

        Statut = "Annulee";
        MotifAnnulation = motif;
        Creneau?.Liberer();

    }
}