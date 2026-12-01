using StudyLink.Api.Models;

namespace StudyLink.Api.Dtos;

public class NouveauMessageDto
{
    public int ExpediteurId { get; set; }
    public int DestinataireId { get; set; }
    public string Contenu { get; set; } = string.Empty;
}

public class MessageDto
{
    public int Id { get; set; }
    public int ExpediteurId { get; set; }
    public int DestinataireId { get; set; }
    public string Contenu { get; set; } = string.Empty;
    public DateTime DateEnvoi { get; set; }
    public bool EstLu { get; set; }

    public static MessageDto FromModel(Message m) => new()
    {
        Id = m.Id,
        ExpediteurId = m.ExpediteurId,
        DestinataireId = m.DestinataireId,
        Contenu = m.Contenu,
        DateEnvoi = m.DateEnvoi,
        EstLu = m.EstLu
    };
}