using IncidentTracker.Api.Dtos;
using IncidentTracker.Core.Models;
using IncidentTracker.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace IncidentTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncidentsController : ControllerBase
{
    private readonly IIncidentRepository _repository;

    public IncidentsController(IIncidentRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<object>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _repository.GetPagedAsync(page, pageSize, cancellationToken);

        var result = items.Select(i => new IncidentReadDto
        {
            Id = i.Id,
            Title = i.Title,
            Description = i.Description,
            Severity = i.Severity,
            Status = i.Status,
            CreatedAt = i.CreatedAt,
            UpdatedAt = i.UpdatedAt
        }).ToList();

        var response = new
        {
            page,
            pageSize,
            totalCount,
            totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            items = result
        };

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<IncidentReadDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var incident = await _repository.GetByIdAsync(id, cancellationToken);

        if (incident == null)
            return NotFound();

        var dto = new IncidentReadDto
        {
            Id = incident.Id,
            Title = incident.Title,
            Description = incident.Description,
            Severity = incident.Severity,
            Status = incident.Status,
            CreatedAt = incident.CreatedAt,
            UpdatedAt = incident.UpdatedAt
        };

        return Ok(dto);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<IncidentReadDto>> Create(IncidentCreateDto dto, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("Title is required.");

        var incident = new Incident
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim() ?? string.Empty,
            Severity = dto.Severity,
            Status = IncidentStatus.Open
        };

        var created = await _repository.AddAsync(incident, cancellationToken);

        var readDto = new IncidentReadDto
        {
            Id = created.Id,
            Title = created.Title,
            Description = created.Description,
            Severity = created.Severity,
            Status = created.Status,
            CreatedAt = created.CreatedAt,
            UpdatedAt = created.UpdatedAt
        };

        return CreatedAtAction(nameof(GetById), new { id = readDto.Id }, readDto);
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<IncidentReadDto>> Update(int id, IncidentUpdateDto dto, CancellationToken cancellationToken)
    {
        var incident = new Incident
        {
            Id = id,
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim() ?? string.Empty,
            Severity = dto.Severity,
            Status = dto.Status
        };

        var updated = await _repository.UpdateAsync(incident, cancellationToken);

        if (updated == null)
            return NotFound();

        var readDto = new IncidentReadDto
        {
            Id = updated.Id,
            Title = updated.Title,
            Description = updated.Description,
            Severity = updated.Severity,
            Status = updated.Status,
            CreatedAt = updated.CreatedAt,
            UpdatedAt = updated.UpdatedAt
        };

        return Ok(readDto);
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _repository.DeleteAsync(id, cancellationToken);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}