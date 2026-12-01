using Microsoft.EntityFrameworkCore;
using StudyLink.Api.Data;
using StudyLink.Api.Models;

namespace StudyLink.Api.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly StudyLinkContext _context;

    public ReservationRepository(StudyLinkContext context)
    {
        _context = context;
    }

    // On charge le créneau, le tuteur du créneau, et le tutoré qui a réservé
    private IQueryable<Reservation> ReservationsCompletes =>
        _context.Reservations
            .Include(r => r.Creneau)
                .ThenInclude(c => c.Tuteur)
            .Include(r => r.Tutore);

    public Reservation? GetById(int id) =>
        ReservationsCompletes.FirstOrDefault(r => r.Id == id);

    // Renvoie toutes les séances où l'étudiant est soit le tutoré, soit le tuteur
    public IEnumerable<Reservation> GetByUtilisateur(int utilisateurId) =>
        ReservationsCompletes
            .Where(r => r.TutoreId == utilisateurId || r.Creneau.TuteurId == utilisateurId)
            .OrderBy(r => r.Creneau.DateHeureDebut)
            .ToList();

    public void Ajouter(Reservation reservation) =>
        _context.Reservations.Add(reservation);

    public void SaveChanges() =>
        _context.SaveChanges();
}