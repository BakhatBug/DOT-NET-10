using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using NetLearn.Models;
using NetLearn.Services;

namespace NetLearn.Controllers;

// A controller is the HTTP-facing part of the feature: it turns web requests
// into calls to application code, then turns the results into HTTP responses.
// [ApiController] enables convenient JSON binding and automatic 400 responses
// when a request fails model validation.
[ApiController]
// [controller] is replaced by this class name without the "Controller" suffix:
// WorkItemsController becomes the base URL /api/WorkItems.
[Route("api/[controller]")]
public sealed class WorkItemsController : ControllerBase
{
    // Keep the service that this controller delegates its work to.
    // readonly means this field is assigned in the constructor and not replaced later.
    private readonly IWorkItemService _workItemService;

    // ASP.NET Core creates this controller and supplies the registered service (DI).
    // The controller does not create or know about the storage implementation itself.
    public WorkItemsController(IWorkItemService workItemService)
    {
        _workItemService = workItemService;
    }

    // [HttpGet] maps GET /api/WorkItems to this method.
    // Page and pageSize come from the query string, e.g. ?page=2&pageSize=25.
    // Range limits protect the database from invalid or unreasonably large requests.
    // Task<T> represents a result that will arrive later; async/await lets the server
    // wait for database I/O without holding a thread idle.
    // ActionResult<T> can represent either data or an HTTP status; Ok(...) sends 200 + JSON.
    [HttpGet]
    public async Task<ActionResult<PagedWorkItemsResponse>> GetAll(
        CancellationToken cancellationToken,
        [FromQuery, Range(1, 1_000_000)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 50)
    {
        var result = await _workItemService.GetPageAsync(
            page,
            pageSize,
            cancellationToken);
        return Ok(result);
    }

    // {id:int} captures an integer from the URL, for example GET /api/WorkItems/1.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkItem>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        // The service returns null when there is no item with this ID.
        var item = await _workItemService.GetByIdAsync(id, cancellationToken);

        // Return 404 when missing; otherwise return 200 with the item as JSON.
        return item is null ? NotFound() : Ok(item);
    }

    // [HttpPost] maps POST /api/WorkItems here. ASP.NET Core reads the request's
    // JSON body into CreateWorkItemRequest before calling this method.
    [HttpPost]
    public async Task<ActionResult<WorkItem>> Create(
        CreateWorkItemRequest request,
        CancellationToken cancellationToken)
    {
        // Trim removes accidental spaces from the beginning and end of the title.
        var item = await _workItemService.CreateAsync(
            request.Title.Trim(),
            cancellationToken);

        // 201 Created means creation succeeded. The Location header points to GetById,
        // so the client can immediately fetch the new item; item is also returned as JSON.
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    // PUT replaces the editable data for the item identified by the URL.
    // The request body must include both Title and IsComplete.
    [HttpPut("{id:int}")]
    public async Task<ActionResult<WorkItem>> Update(
        int id,
        UpdateWorkItemRequest request,
        CancellationToken cancellationToken)
    {
        var item = await _workItemService.UpdateAsync(
            id,
            request.Title.Trim(),
            request.IsComplete,
            cancellationToken);

        // An unknown ID is not created by PUT; report that it was not found.
        return item is null ? NotFound() : Ok(item);
    }

    // DELETE removes the item identified by the URL.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var wasDeleted = await _workItemService.DeleteAsync(id, cancellationToken);

        // 204 means deletion succeeded and there is intentionally no response body.
        return wasDeleted ? NoContent() : NotFound();
    }
}
