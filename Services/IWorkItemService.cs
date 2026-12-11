using NetLearn.Models;

namespace NetLearn.Services;

// An interface is a contract: it lists operations a service promises to provide,
// without saying how it stores or finds the data.
// The controller depends on this contract so storage can later change to a database
// without rewriting the HTTP endpoints.
public interface IWorkItemService
{
    // Return one bounded page plus metadata, rather than loading every database row at once.
    Task<PagedWorkItemsResponse> GetPageAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    // The ? means "possibly null": no matching ID is a normal result, not an exception.
    Task<WorkItem?> GetByIdAsync(int id, CancellationToken cancellationToken);

    // Create an item and return the created value so the API can send it to the client.
    Task<WorkItem> CreateAsync(string title, CancellationToken cancellationToken);

    // Replace the editable fields of an existing item; null means its ID was not found.
    Task<WorkItem?> UpdateAsync(
        int id,
        string title,
        bool isComplete,
        CancellationToken cancellationToken);

    // Delete by ID; false means there was no item to delete.
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
