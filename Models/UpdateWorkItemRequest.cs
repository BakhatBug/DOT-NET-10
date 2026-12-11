using System.ComponentModel.DataAnnotations;

namespace NetLearn.Models;

// PUT replaces the editable fields, so the client must send both Title and IsComplete.
public sealed record UpdateWorkItemRequest
{
    [Required, StringLength(120, MinimumLength = 1)]
    public required string Title { get; init; }

    public required bool IsComplete { get; init; }
}
