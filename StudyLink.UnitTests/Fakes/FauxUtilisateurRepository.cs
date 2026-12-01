using StudyLink.Api.Models;
using StudyLink.Api.Repositories;

namespace StudyLink.UnitTests.Fakes;

public class FauxUtilisateurRepository : IUtilisateurRepository
{
    public List<Utilisateur> Utilisateurs { get; } = [];
    public bool SaveChangesAppele { get; private set; }

    public Utilisateur? GetById(int id) => Utilisateurs.FirstOrDefault(u => u.Id == id);

    public Utilisateur? GetByEmail(string email) =>
        Utilisateurs.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    public void Ajouter(Utilisateur utilisateur)
    {
        if (utilisateur.Id == 0)
            utilisateur.Id = Utilisateurs.Count + 1;
        Utilisateurs.Add(utilisateur);
    }

    public void SaveChanges() => SaveChangesAppele = true;
}