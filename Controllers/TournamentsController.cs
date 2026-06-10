using GameTournamentApi.Dtos;
using GameTournamentApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameTournamentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TournamentsController : ControllerBase
{
    private readonly ITournamentService _service;

    public TournamentsController(ITournamentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<TournamentResponseDto>>> GetAll([FromQuery] string? search)
    {
        var tournaments = await _service.GetAllAsync(search);
        return Ok(tournaments);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TournamentResponseDto>> GetById(int id)
    {
        var tournament = await _service.GetByIdAsync(id);

        if (tournament == null)
        {
            return NotFound();
        }

        return Ok(tournament);
    }

    [HttpPost]
    public async Task<ActionResult<TournamentResponseDto>> Create(TournamentCreateDto dto)
    {
        var tournament = await _service.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id = tournament.Id }, tournament);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TournamentUpdateDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}