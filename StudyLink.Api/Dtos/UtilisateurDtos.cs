using StudyLink.Api.Models;

namespace StudyLink.Api.Dtos;

public class InscriptionDto
{
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string MotDePasse { get; set; } = string.Empty;
    public string Promo { get; set; } = "1A";
    public bool EstTuteur { get; set; }
    public string Bio { get; set; } = string.Empty;
}

public class ConnexionDto
{
    public string Email { get; set; } = string.Empty;
    public string MotDePasse { get; set; } = string.Empty;
}

public class UtilisateurDto
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Promo { get; set; } = string.Empty;
    public bool EstTuteur { get; set; }
    public string Bio { get; set; } = string.Empty;

    public static UtilisateurDto FromModel(Utilisateur u) => new()
    {
        Id = u.Id,
        Nom = u.Nom,
        Prenom = u.Prenom,
        Email = u.Email,
        Promo = u.Promo,
        EstTuteur = u.EstTuteur,
        Bio = u.Bio
    };
}