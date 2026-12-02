using StudyLink.Api.Models;
using StudyLink.Api.Repositories;

namespace StudyLink.UnitTests.Fakes;

public class FauxCreneauRepository : ICreneauRepository
{
    public List<Creneau> Creneaux { get; } = [];
    public bool SaveChangesAppele { get; private set; }

    public IEnumerable<Creneau> GetDisponibles(string? matiere = null)
    {
        var requete = Creneaux.Where(c => !c.EstReserve);
        if (!string.IsNullOrWhiteSpace(matiere))
            requete = requete.Where(c => c.Matiere.Equals(matiere, StringComparison.OrdinalIgnoreCase));
        return requete.ToList();
    }

    public Creneau? GetById(int id) => Creneaux.FirstOrDefault(c => c.Id == id);

    public void Ajouter(Creneau creneau)
    {
        if (creneau.Id == 0)
            creneau.Id = Creneaux.Count + 1;
        Creneaux.Add(creneau);
    }

    public void SaveChanges() => SaveChangesAppele = true;
}