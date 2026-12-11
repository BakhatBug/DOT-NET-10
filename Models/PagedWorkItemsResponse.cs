namespace NetLearn.Models;

// The response includes both this page's items and enough information to request another page.
public sealed record PagedWorkItemsResponse(
    IReadOnlyList<WorkItem> Items,
    int Page,
    int PageSize,
    int TotalCount);
