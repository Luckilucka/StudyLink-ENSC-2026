using StudyLink.Api.Models;
using StudyLink.Api.Repositories;

namespace StudyLink.UnitTests.Fakes;

public class FauxReservationRepository : IReservationRepository
{
    public List<Reservation> Reservations { get; } = [];
    public bool SaveChangesAppele { get; private set; }

    public Reservation? GetById(int id) => Reservations.FirstOrDefault(r => r.Id == id);

    public IEnumerable<Reservation> GetByUtilisateur(int utilisateurId) =>
        Reservations.Where(r => r.TutoreId == utilisateurId || r.Creneau?.TuteurId == utilisateurId).ToList();

    public void Ajouter(Reservation reservation)
    {
        if (reservation.Id == 0)
            reservation.Id = Reservations.Count + 1;
        Reservations.Add(reservation);
    }

    public void SaveChanges() => SaveChangesAppele = true;
}