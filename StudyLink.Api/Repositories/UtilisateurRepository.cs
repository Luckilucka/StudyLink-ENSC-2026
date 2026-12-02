using StudyLink.Api.Data;
using StudyLink.Api.Models;

namespace StudyLink.Api.Repositories;

public class UtilisateurRepository : IUtilisateurRepository
{
    private readonly StudyLinkContext _context;

    public UtilisateurRepository(StudyLinkContext context)
    {
        _context = context;
    }

    public Utilisateur? GetById(int id) =>
        _context.Utilisateurs.FirstOrDefault(u => u.Id == id);

    public Utilisateur? GetByEmail(string email) =>
        _context.Utilisateurs.FirstOrDefault(u => u.Email.ToLower() == email.ToLower());

    public void Ajouter(Utilisateur utilisateur) =>
        _context.Utilisateurs.Add(utilisateur);

    public void SaveChanges() =>
        _context.SaveChanges();
}