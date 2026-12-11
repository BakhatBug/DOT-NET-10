using System.ComponentModel.DataAnnotations;

namespace NetLearn.Models;

// This is a request DTO (Data Transfer Object): the allowed shape of the JSON
// a client sends when asking the API to create a work item.
public sealed record CreateWorkItemRequest(
    // Required rejects missing/blank titles; StringLength limits the title to 120 characters.
    // [ApiController] makes ASP.NET Core return 400 Bad Request if these rules fail.
    [Required, StringLength(120, MinimumLength = 1)] string Title);
