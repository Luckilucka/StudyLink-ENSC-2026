using StudyLink.Api.Models;

namespace StudyLink.Api.Repositories;

public interface IUtilisateurRepository
{
    Utilisateur? GetById(int id);
    Utilisateur? GetByEmail(string email);
    void Ajouter(Utilisateur utilisateur);
    void SaveChanges();
}