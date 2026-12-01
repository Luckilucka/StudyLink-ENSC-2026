using StudyLink.Api.Exceptions;
using StudyLink.Api.Models;
using StudyLink.Api.Repositories;

namespace StudyLink.Api.Services;

public class ReservationService
{
    private readonly ICreneauRepository _creneauRepo;
    private readonly IReservationRepository _reservationRepo;
    private readonly IUtilisateurRepository _utilisateurRepo;

    public ReservationService(
        ICreneauRepository creneauRepo,
        IReservationRepository reservationRepo,
        IUtilisateurRepository utilisateurRepo)
    {
        _creneauRepo = creneauRepo;
        _reservationRepo = reservationRepo;
        _utilisateurRepo = utilisateurRepo;
    }

    public Reservation ReserverCreneau(int creneauId, int tutoreId)
    {
        // 1. CHARGER
        var creneau = _creneauRepo.GetById(creneauId)
            ?? throw new NotFoundException($"Créneau {creneauId} introuvable.");
        var tutore = _utilisateurRepo.GetById(tutoreId)
            ?? throw new NotFoundException($"Utilisateur {tutoreId} introuvable.");

        if (creneau.TuteurId == tutore.Id)
            throw new DomainValidationException("Impossible de réserver son propre créneau.");

        // 2. AGIR (les invariants sont vérifiés dans le modèle)
        creneau.Reserver();
        var reservation = new Reservation
        {
            CreneauId = creneau.Id,
            Creneau = creneau,
            TutoreId = tutore.Id,
            Tutore = tutore
        };
        _reservationRepo.Ajouter(reservation);

        // 3. ENREGISTRER (une seule transaction atomique)
        _reservationRepo.SaveChanges();
        return reservation;
    }

    public Reservation AnnulerReservation(int reservationId, string motif)
    {
        // 1. CHARGER
        var reservation = _reservationRepo.GetById(reservationId)
            ?? throw new NotFoundException($"Réservation {reservationId} introuvable.");

        // 2. AGIR (les invariants sont vérifiés dans le modèle)
        reservation.Annuler(motif);

        // 3. ENREGISTRER (une seule transaction atomique)
        _reservationRepo.SaveChanges();
        return reservation;
    }   
}
