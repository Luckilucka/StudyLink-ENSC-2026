using StudyLink.Api.Data;
using StudyLink.Api.Models;

namespace StudyLink.Api.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly StudyLinkContext _context;

    public MessageRepository(StudyLinkContext context)
    {
        _context = context;
    }

    public IEnumerable<Message> GetMessagesUtilisateur(int utilisateurId) =>
        _context.Messages
            .Where(m => m.ExpediteurId == utilisateurId || m.DestinataireId == utilisateurId)
            .OrderBy(m => m.DateEnvoi)
            .ToList();

    public IEnumerable<Message> GetConversation(int utilisateur1Id, int utilisateur2Id) =>
        _context.Messages
            .Where(m =>
                (m.ExpediteurId == utilisateur1Id && m.DestinataireId == utilisateur2Id) ||
                (m.ExpediteurId == utilisateur2Id && m.DestinataireId == utilisateur1Id))
            .OrderBy(m => m.DateEnvoi)
            .ToList();

    public void Ajouter(Message message) =>
        _context.Messages.Add(message);

    public void SaveChanges() =>
        _context.SaveChanges();
}