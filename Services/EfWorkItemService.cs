using Microsoft.EntityFrameworkCore;
using NetLearn.Data;
using NetLearn.Models;

namespace NetLearn.Services;

// This service implements the same contract as the old in-memory version,
// but now asks EF Core to read and write a persistent SQLite database.
public sealed class EfWorkItemService : IWorkItemService
{
    private readonly WorkItemsDbContext _dbContext;

    public EfWorkItemService(WorkItemsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Fetch only the requested slice. CountAsync supplies totalCount so the client
    // can show how many results and pages exist; Skip/Take become SQL OFFSET/LIMIT.
    public async Task<PagedWorkItemsResponse> GetPageAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        // AsNoTracking is efficient for these read-only results; OrderBy gives pages
        // a stable order so records do not move unpredictably between pages.
        var query = _dbContext.WorkItems
            .AsNoTracking()
            .OrderBy(item => item.Id);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedWorkItemsResponse(items, page, pageSize, totalCount);
    }

    // FirstOrDefaultAsync returns null if the database has no matching row.
    public async Task<WorkItem?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken) =>
        await _dbContext.WorkItems
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

    public async Task<WorkItem> CreateAsync(
        string title,
        CancellationToken cancellationToken)
    {
        // Add tells EF Core to track this new entity as something to insert.
        var item = new WorkItem(title);
        _dbContext.WorkItems.Add(item);

        // SaveChangesAsync sends the INSERT to SQLite; SQLite generates the ID.
        await _dbContext.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<WorkItem?> UpdateAsync(
        int id,
        string title,
        bool isComplete,
        CancellationToken cancellationToken)
    {
        // This query is tracked (unlike the read-only queries above), so EF Core
        // can detect the changes made to the entity and save them.
        var item = await _dbContext.WorkItems
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (item is null)
        {
            return null;
        }

        item.Update(title, isComplete);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var item = await _dbContext.WorkItems
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (item is null)
        {
            return false;
        }

        // Remove marks the tracked entity for deletion; SaveChangesAsync sends DELETE to SQLite.
        _dbContext.WorkItems.Remove(item);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
