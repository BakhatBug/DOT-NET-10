using Microsoft.EntityFrameworkCore;
using NetLearn.Models;

namespace NetLearn.Data;

// DbContext is EF Core's session with the database: it builds queries,
// tracks changes, and saves them. DI creates one context for each web request.
public sealed class WorkItemsDbContext : DbContext
{
    public WorkItemsDbContext(DbContextOptions<WorkItemsDbContext> options)
        : base(options)
    {
    }

    // DbSet represents the collection/table of work items and is the starting
    // point for queries such as _dbContext.WorkItems.Where(...).
    public DbSet<WorkItem> WorkItems => Set<WorkItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // These fixed starter rows are inserted by the initial database migration.
        modelBuilder.Entity<WorkItem>().HasData(
            new { Id = 1, Title = "Read the project structure", IsComplete = true },
            new { Id = 2, Title = "Trace an API request", IsComplete = false });
    }
}
