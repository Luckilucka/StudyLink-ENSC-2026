using StudyLink.Api.Models;

namespace StudyLink.Api.Repositories;

public interface IMessageRepository
{
    IEnumerable<Message> GetConversation(int utilisateur1Id, int utilisateur2Id);
    IEnumerable<Message> GetMessagesUtilisateur(int utilisateurId);
    void Ajouter(Message message);
    void SaveChanges();
}