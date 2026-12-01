using StudyLink.Api.Exceptions;
using StudyLink.Api.Models;
using StudyLink.Api.Services;
using StudyLink.UnitTests.Fakes;

namespace StudyLink.UnitTests;

[TestClass]
public class ReservationServiceTests
{
    private FauxCreneauRepository _creneauRepo = null!;
    private FauxReservationRepository _reservationRepo = null!;
    private FauxUtilisateurRepository _utilisateurRepo = null!;
    private ReservationService _service = null!;

    private Utilisateur _tuteur = null!;
    private Utilisateur _tutore = null!;
    private Creneau _creneau = null!;

    [TestInitialize]
    public void Initialiser()
    {
        _creneauRepo = new FauxCreneauRepository();
        _reservationRepo = new FauxReservationRepository();
        _utilisateurRepo = new FauxUtilisateurRepository();
        _service = new ReservationService(_creneauRepo, _reservationRepo, _utilisateurRepo);

        _tuteur = new Utilisateur { Id = 1, Nom = "Dupont", Prenom = "Alice", Email = "alice@ensc.fr", Promo = "2A", EstTuteur = true };
        _tutore = new Utilisateur { Id = 2, Nom = "Martin", Prenom = "Bob", Email = "bob@ensc.fr", Promo = "1A", EstTuteur = false };
        _utilisateurRepo.Ajouter(_tuteur);
        _utilisateurRepo.Ajouter(_tutore);

        _creneau = new Creneau
        {
            Id = 10,
            Matiere = "Algorithmique C#",
            Description = "Révisions partiel",
            DateHeureDebut = DateTime.Now.AddDays(2),
            DureeMinutes = 60,
            Lieu = "Salle 104",
            TuteurId = _tuteur.Id,
            Tuteur = _tuteur
        };
        _creneauRepo.Ajouter(_creneau);
    }

    [TestMethod]
    public void ReserverCreneau_Nominal_CreeReservationEtVerrouilleCreneau()
    {
        // Act
        var reservation = _service.ReserverCreneau(_creneau.Id, _tutore.Id);

        // Assert
        Assert.IsTrue(_creneau.EstReserve);
        Assert.AreEqual("Confirmee", reservation.Statut);
        Assert.AreEqual(_tutore.Id, reservation.TutoreId);
        Assert.AreEqual(1, _reservationRepo.Reservations.Count);
        Assert.IsTrue(_reservationRepo.SaveChangesAppele);
    }

    [TestMethod]
    public void ReserverCreneau_DejaReserve_LeveDomainValidationException()
    {
        // Arrange : on réserve une première fois
        _service.ReserverCreneau(_creneau.Id, _tutore.Id);

        // Act & Assert : une seconde réservation doit échouer
        Assert.ThrowsException<DomainValidationException>(() =>
            _service.ReserverCreneau(_creneau.Id, _tutore.Id));
    }

    [TestMethod]
    public void AnnulerReservation_MotifVide_LeveDomainValidationException()
    {
        // Arrange
        var reservation = _service.ReserverCreneau(_creneau.Id, _tutore.Id);

        // Act & Assert
        Assert.ThrowsException<DomainValidationException>(() =>
            _service.AnnulerReservation(reservation.Id, "   "));
    }

    [TestMethod]
    public void AnnulerReservation_Valide_AnnuleEtLibereCreneau()
    {
        // Arrange
        var reservation = _service.ReserverCreneau(_creneau.Id, _tutore.Id);

        // Act
        _service.AnnulerReservation(reservation.Id, "Empêchement médical");

        // Assert
        Assert.AreEqual("Annulee", reservation.Statut);
        Assert.AreEqual("Empêchement médical", reservation.MotifAnnulation);
        Assert.IsFalse(_creneau.EstReserve);
    }
}