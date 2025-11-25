using IncidentTracker.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace IncidentTracker.Infrastructure.Data;

public class IncidentDbContext : DbContext
{
    public IncidentDbContext(DbContextOptions<IncidentDbContext> options)
        : base(options)
    {
    }

    public DbSet<Incident> Incidents => Set<Incident>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var incident = modelBuilder.Entity<Incident>();

        incident.ToTable("incidents");
        incident.HasKey(i => i.Id);

        incident.Property(i => i.Title)
            .IsRequired()
            .HasMaxLength(200);

        incident.Property(i => i.Description)
            .HasMaxLength(4000);

        incident.Property(i => i.Severity)
            .IsRequired();

        incident.Property(i => i.Status)
            .IsRequired();

        incident.Property(i => i.CreatedAt)
            .IsRequired();
    }
}