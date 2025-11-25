using IncidentTracker.Core.Models;

namespace IncidentTracker.Infrastructure.Repositories;

public interface IIncidentRepository
{
    Task<List<Incident>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<(List<Incident> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Incident?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Incident> AddAsync(Incident incident, CancellationToken cancellationToken = default);
    Task<Incident?> UpdateAsync(Incident incident, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}