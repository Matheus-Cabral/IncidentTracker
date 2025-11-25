using IncidentTracker.Core.Models;
using IncidentTracker.Infrastructure.Data;
using IncidentTracker.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace IncidentTracker.Tests.Repositories;

public class IncidentRepositoryTests
{
    private static IncidentDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<IncidentDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new IncidentDbContext(options);
    }

    [Fact]
    public async Task AddAsync_ShouldPersistIncident()
    {
        // arrange
        using var db = CreateInMemoryDbContext();
        var repo = new IncidentRepository(db);

        var incident = new Incident
        {
            Title = "Test incident",
            Description = "Just a test",
            Severity = IncidentSeverity.High
        };

        // act
        var result = await repo.AddAsync(incident);
        var all = await repo.GetAllAsync();

        // assert
        result.Id.Should().BeGreaterThan(0);
        all.Should().HaveCount(1);
        all[0].Title.Should().Be("Test incident");
        all[0].Severity.Should().Be(IncidentSeverity.High);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateExistingIncident()
    {
        using var db = CreateInMemoryDbContext();
        var repo = new IncidentRepository(db);

        var incident = new Incident
        {
            Title = "Original",
            Description = "Original desc",
            Severity = IncidentSeverity.Low
        };

        var created = await repo.AddAsync(incident);

        created.Title = "Updated";
        created.Severity = IncidentSeverity.Critical;

        var updated = await repo.UpdateAsync(created);

        updated.Should().NotBeNull();
        updated!.Title.Should().Be("Updated");
        updated.Severity.Should().Be(IncidentSeverity.Critical);
        updated.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveIncident()
    {
        using var db = CreateInMemoryDbContext();
        var repo = new IncidentRepository(db);

        var incident = new Incident
        {
            Title = "To delete",
            Description = "To delete",
            Severity = IncidentSeverity.Medium
        };

        var created = await repo.AddAsync(incident);

        var deleted = await repo.DeleteAsync(created.Id);
        var all = await repo.GetAllAsync();

        deleted.Should().BeTrue();
        all.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
    {
        using var db = CreateInMemoryDbContext();
        var repo = new IncidentRepository(db);

        var incident = await repo.GetByIdAsync(999);

        incident.Should().BeNull();
    }
}
