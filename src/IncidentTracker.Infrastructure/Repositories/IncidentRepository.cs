using IncidentTracker.Core.Models;
using IncidentTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IncidentTracker.Infrastructure.Repositories;

public class IncidentRepository : IIncidentRepository
{
    private readonly IncidentDbContext _db;

    public IncidentRepository(IncidentDbContext db)
    {
        _db = db;
    }

    public async Task<List<Incident>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Incidents
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Incident?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.Incidents
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Incident> AddAsync(Incident incident, CancellationToken cancellationToken = default)
    {
        incident.CreatedAt = DateTime.UtcNow;
        incident.UpdatedAt = null;

        _db.Incidents.Add(incident);
        await _db.SaveChangesAsync(cancellationToken);

        return incident;
    }

    public async Task<Incident?> UpdateAsync(Incident incident, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Incidents
            .FirstOrDefaultAsync(i => i.Id == incident.Id, cancellationToken);

        if (existing == null)
            return null;

        existing.Title = incident.Title;
        existing.Description = incident.Description;
        existing.Severity = incident.Severity;
        existing.Status = incident.Status;
        existing.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return existing;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Incidents
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

        if (existing == null)
            return false;

        _db.Incidents.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<(List<Incident> Items, int TotalCount)> GetPagedAsync(
    int page,
    int pageSize,
    CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var query = _db.Incidents.AsQueryable();

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(i => i.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}