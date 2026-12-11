namespace NetLearn.Models;

// This is the work-item entity: EF Core maps its properties to database columns,
// and the API also serializes it as JSON when returning a work item.
public sealed class WorkItem
{
    // EF Core uses this private constructor when it rebuilds an entity from a database row.
    private WorkItem()
    {
    }

    public WorkItem(string title, bool isComplete = false)
    {
        Title = NormalizeTitle(title);
        IsComplete = isComplete;
    }

    // EF Core configures Id as a generated primary key; the database assigns it on insert.
    // Private setters keep ordinary application code from changing these values freely.
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public bool IsComplete { get; private set; }

    // Keep edits behind a method so callers change the entity through one clear operation.
    public void Update(string title, bool isComplete)
    {
        var normalizedTitle = NormalizeTitle(title);
        Title = normalizedTitle;
        IsComplete = isComplete;
    }

    private static string NormalizeTitle(string title)
    {
        ArgumentNullException.ThrowIfNull(title);

        var normalizedTitle = title.Trim();
        if (normalizedTitle.Length == 0)
        {
            throw new ArgumentException("Title cannot be empty or whitespace.", nameof(title));
        }

        return normalizedTitle;
    }
}
