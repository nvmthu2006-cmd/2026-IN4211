using EduHub.API.Contracts;
using EduHub.Application.Common;
using EduHub.Application.Dtos;
using EduHub.Application.Events;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController(EventService service, GetEventsQueryHandler listHandler) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<EventDto>>> GetAll(
        [FromQuery] Guid? clubId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
        => Ok(await listHandler.HandleAsync(new GetEventsQuery(clubId, search, page, pageSize), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EventDto>> GetById(Guid id, CancellationToken ct = default)
        => Ok(await service.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<EventDto>> Create(CreateEventRequest req, CancellationToken ct = default)
    {
        var dto = await service.CreateAsync(
            new CreateEventCommand(
                Name: req.Name,
                Description: req.Description,
                Location: req.Location,
                StartTime: req.StartTime,
                Capacity: req.Capacity,
                ClubId: req.ClubId),
            ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<EventDto>> Update(Guid id, UpdateEventRequest req, CancellationToken ct = default)
        => Ok(await service.UpdateAsync(
            id,
            new UpdateEventCommand(
                Name: req.Name,
                Description: req.Description,
                Location: req.Location,
                StartTime: req.StartTime,
                Capacity: req.Capacity),
            ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}