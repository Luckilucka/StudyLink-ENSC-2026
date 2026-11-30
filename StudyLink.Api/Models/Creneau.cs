public class Creneau
{
    public int Id { get; set; }
    public string Matiere { get; set; }
    public string Description { get; set; }
    public DateTime DateHeureDebut { get; set; }
    public DateTime DateHeureFin { get; set; }
    public int DureeMinutes { get; set; }
    public string Lieu { get; set; }
    public bool EstReserve { get; private set; }
    public int TuteurId { get; set; }
    public Utilisateur Tuteur { get; set; }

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