using Microsoft.AspNetCore.Mvc;
using StudyLink.Api.Dtos;
using StudyLink.Api.Exceptions;
using StudyLink.Api.Models;
using StudyLink.Api.Repositories;
using StudyLink.Api.Services;

namespace StudyLink.Api.Controllers;

[ApiController]
[Route("api/creneaux")]
public class CreneauxController : ControllerBase
{
    private readonly ICreneauRepository _creneauRepo;
    private readonly ReservationService _reservationService;

    public CreneauxController(ICreneauRepository creneauRepo, ReservationService reservationService)
    {
        _creneauRepo = creneauRepo;
        _reservationService = reservationService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<CreneauDto>> GetAll([FromQuery] string? matiere)
    {
        var dtos = _creneauRepo.GetDisponibles(matiere).Select(CreneauDto.FromModel);
        return Ok(dtos);
    }

    [HttpPost]
    public ActionResult<CreneauDto> Creer([FromBody] NouveauCreneauDto dto)
    {
        var creneau = new Creneau
        {
            Matiere = dto.Matiere,
            Description = dto.Description,
            DateHeureDebut = dto.DateHeureDebut,
            DureeMinutes = dto.DureeMinutes,
            Lieu = dto.Lieu,
            TuteurId = dto.TuteurId
        };
        _creneauRepo.Ajouter(creneau);
        _creneauRepo.SaveChanges();

        var cree = _creneauRepo.GetById(creneau.Id)!;
        return CreatedAtAction(nameof(GetAll), new { id = cree.Id }, CreneauDto.FromModel(cree));
    }

    [HttpPost("{id}/reservation")]
    public ActionResult<ReservationDto> Reserver(int id, [FromBody] DemandeReservationDto dto)
    {
        try
        {
            var reservation = _reservationService.ReserverCreneau(id, dto.TutoreId);
            return Ok(ReservationDto.FromModel(reservation));
        }
        catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (DomainValidationException ex) { return BadRequest(new { message = ex.Message }); }
    }
}