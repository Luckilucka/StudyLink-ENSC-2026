using Microsoft.AspNetCore.Mvc;
using StudyLink.Api.Dtos;
using StudyLink.Api.Models;
using StudyLink.Api.Repositories;

namespace StudyLink.Api.Controllers;

[ApiController]
[Route("api/messages")]
public class MessagesController : ControllerBase
{
    private readonly IMessageRepository _messageRepo;

    public MessagesController(IMessageRepository messageRepo)
    {
        _messageRepo = messageRepo;
    }

    [HttpGet("utilisateur/{utilisateurId}")]
    public ActionResult<IEnumerable<MessageDto>> GetMessagesUtilisateur(int utilisateurId)
    {
        var messages = _messageRepo.GetMessagesUtilisateur(utilisateurId)
            .Select(MessageDto.FromModel);
        return Ok(messages); // 200 OK
    }

    [HttpGet("conversation")]
    public ActionResult<IEnumerable<MessageDto>> GetConversation([FromQuery] int user1, [FromQuery] int user2)
    {
        var conversation = _messageRepo.GetConversation(user1, user2)
            .Select(MessageDto.FromModel);
        return Ok(conversation); // 200 OK
    }

    [HttpPost]
    public ActionResult<MessageDto> Envoyer([FromBody] NouveauMessageDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Contenu))
            return BadRequest(new { message = "Le contenu du message ne peut pas être vide." }); // 400

        if (dto.ExpediteurId == dto.DestinataireId)
            return BadRequest(new { message = "Vous ne pouvez pas vous envoyer un message à vous-même." }); // 400

        var message = new Message
        {
            ExpediteurId = dto.ExpediteurId,
            DestinataireId = dto.DestinataireId,
            Contenu = dto.Contenu.Trim(),
            DateEnvoi = DateTime.UtcNow,
            EstLu = false
        };

        _messageRepo.Ajouter(message);
        _messageRepo.SaveChanges();

        return CreatedAtAction(
            nameof(GetConversation),
            new { user1 = message.ExpediteurId, user2 = message.DestinataireId },
            MessageDto.FromModel(message)); // 201 Created
    }
}