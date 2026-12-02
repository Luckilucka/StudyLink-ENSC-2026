using StudyLink.Api.Models;

namespace StudyLink.Api.Repositories;

public interface IReservationRepository
{
    Reservation? GetById(int id);
    IEnumerable<Reservation> GetByUtilisateur(int utilisateurId);
    void Ajouter(Reservation reservation);
    void SaveChanges();
}