using StudyLink.Api.Models;

namespace StudyLink.Api.Repositories;

public interface ICreneauRepository
{
    IEnumerable<Creneau> GetDisponibles(string? matiere = null);
    Creneau? GetById(int id);
    void Ajouter(Creneau creneau);
    void SaveChanges();
}
