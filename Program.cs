using Microsoft.EntityFrameworkCore;
using NetLearn.Data;
using NetLearn.Services;

// This optional one-off mode seeds development data without opening an HTTP server.
var seedSampleData = args.Contains("--seed-sample-data", StringComparer.OrdinalIgnoreCase);
var hostArgs = args
    .Where(argument => !string.Equals(
        argument,
        "--seed-sample-data",
        StringComparison.OrdinalIgnoreCase))
    .ToArray();

// This is the app's entry point: .NET begins running these top-level statements here.
// CreateBuilder prepares ASP.NET Core's host and configuration, including logging,
// settings from command-line/environment values, and the dependency-injection container.
var builder = WebApplication.CreateBuilder(hostArgs);

// Register the services that controller-based APIs need: routing requests to
// controller methods, reading JSON into C# objects, validating input, and writing JSON responses.
// This makes controllers available; MapControllers below makes their routes reachable.
builder.Services.AddControllers();

// Read the database connection string from appsettings.json. Fail clearly at startup
// if it is missing, rather than starting an API that cannot access its database.
var connectionString = builder.Configuration.GetConnectionString("WorkItems")
    ?? throw new InvalidOperationException("Connection string 'WorkItems' is missing.");

// Register one EF Core database context per HTTP request. A DbContext tracks changes
// for one unit of work and is not designed to be shared by simultaneous requests.
builder.Services.AddDbContext<WorkItemsDbContext>(options =>
    options.UseSqlite(connectionString));

// The service also uses the request's DbContext, so give it the same per-request lifetime.
builder.Services.AddScoped<IWorkItemService, EfWorkItemService>();

// Build turns the configured builder into the web application that will handle requests.
var app = builder.Build();

// Find controller route attributes (such as [HttpGet]) and register those URLs
// with the web app. AddControllers registers controller support; this maps their URLs.
app.MapControllers();

if (seedSampleData)
{
    // Seed on an explicit command so ordinary API startup never inserts sample records.
    await SampleDataSeeder.SeedAsync(app.Services);
    return;
}

// Start the web server and keep the app running until it is shut down.
await app.RunAsync();

