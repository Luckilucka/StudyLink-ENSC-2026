using Microsoft.EntityFrameworkCore;
using StudyLink.Api.Data;
using StudyLink.Api.Models;

namespace StudyLink.Api.Repositories;

public class CreneauRepository : ICreneauRepository
{
    private readonly StudyLinkContext _context;

    public CreneauRepository(StudyLinkContext context)
    {
        _context = context;
    }

    // Propriété privée pour factoriser le chargement du Tuteur (comme vu au CM4)
    private IQueryable<Creneau> CreneauxComplets =>
        _context.Creneaux.Include(c => c.Tuteur);

    public IEnumerable<Creneau> GetDisponibles(string? matiere = null)
    {
        var requete = CreneauxComplets
            .Where(c => !c.EstReserve);

        if (!string.IsNullOrWhiteSpace(matiere))
        {
            requete = requete.Where(c => c.Matiere.ToLower() == matiere.ToLower());
        }

        return requete
            .OrderBy(c => c.DateHeureDebut)
            .ToList();
    }

    public Creneau? GetById(int id) =>
        CreneauxComplets.FirstOrDefault(c => c.Id == id);

    public void Ajouter(Creneau creneau) =>
        _context.Creneaux.Add(creneau);

    public void SaveChanges() =>
        _context.SaveChanges();
}