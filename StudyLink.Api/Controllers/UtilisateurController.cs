using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudyLink.Api.Dtos;
using StudyLink.Api.Models;
using StudyLink.Api.Repositories;

namespace StudyLink.Api.Controllers;

[ApiController]
[Route("api/utilisateurs")]
public class UtilisateursController : ControllerBase
{
    private readonly IUtilisateurRepository _utilisateurRepo;
    private readonly PasswordHasher<Utilisateur> _passwordHasher = new();

    public UtilisateursController(IUtilisateurRepository utilisateurRepo)
    {
        _utilisateurRepo = utilisateurRepo;
    }

    [HttpPost("inscription")]
    public ActionResult<UtilisateurDto> Inscription([FromBody] InscriptionDto dto)
    {
        if (_utilisateurRepo.GetByEmail(dto.Email) != null)
            return BadRequest(new { message = "Un compte existe déjà avec cette adresse email." });

        var utilisateur = new Utilisateur
        {
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Email = dto.Email,
            Promo = dto.Promo,
            EstTuteur = dto.EstTuteur,
            Bio = dto.Bio
        };
        utilisateur.MotDePasseHash = _passwordHasher.HashPassword(utilisateur, dto.MotDePasse);

        _utilisateurRepo.Ajouter(utilisateur);
        _utilisateurRepo.SaveChanges();

        return CreatedAtAction(nameof(Inscription), new { id = utilisateur.Id }, UtilisateurDto.FromModel(utilisateur));
    }

    [HttpPost("connexion")]
    public ActionResult<UtilisateurDto> Connexion([FromBody] ConnexionDto dto)
    {
        var utilisateur = _utilisateurRepo.GetByEmail(dto.Email);
        if (utilisateur == null)
            return Unauthorized(new { message = "Email ou mot de passe incorrect." });

        var resultat = _passwordHasher.VerifyHashedPassword(utilisateur, utilisateur.MotDePasseHash, dto.MotDePasse);
        if (resultat == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Email ou mot de passe incorrect." });

        return Ok(UtilisateurDto.FromModel(utilisateur));
    }
}