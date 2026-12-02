using Microsoft.AspNetCore.Mvc;
using StudyLink.Api.Dtos;
using StudyLink.Api.Exceptions;
using StudyLink.Api.Repositories;
using StudyLink.Api.Services;

namespace StudyLink.Api.Controllers;

[ApiController]
[Route("api/reservations")]
public class ReservationsController : ControllerBase
{
    private readonly IReservationRepository _reservationRepo;
    private readonly ReservationService _reservationService;

    public ReservationsController(IReservationRepository reservationRepo, ReservationService reservationService)
    {
        _reservationRepo = reservationRepo;
        _reservationService = reservationService;
    }

    [HttpGet("utilisateur/{utilisateurId}")]
    public ActionResult<IEnumerable<ReservationDto>> GetMesSeances(int utilisateurId)
    {
        var seances = _reservationRepo.GetByUtilisateur(utilisateurId)
            .Select(ReservationDto.FromModel);
        return Ok(seances);
    }

    [HttpPost("{id}/annulation")]
    public IActionResult Annuler(int id, [FromBody] AnnulationDto dto)
    {
        try
        {
            _reservationService.AnnulerReservation(id, dto.Motif);
            return NoContent(); // 204 No Content
        }
        catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (DomainValidationException ex) { return BadRequest(new { message = ex.Message }); }
    }
}