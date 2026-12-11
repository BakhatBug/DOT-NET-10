using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NetLearn.Models;

namespace NetLearn.Data;

// Creates development-only sample rows when explicitly requested from the command line.
public static class SampleDataSeeder
{
    private const int SampleCount = 10_000;
    private const string SampleTitlePrefix = "Sample #";

    private static readonly string[] Activities =
    [
        "Review API behavior",
        "Write a unit test",
        "Update project documentation",
        "Investigate a production issue",
        "Improve database performance",
        "Prepare a deployment"
    ];

    public static async Task SeedAsync(IServiceProvider services)
    {
        // A scope gives this one-off command the same scoped DbContext lifetime as a request.
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<WorkItemsDbContext>();

        // Apply any pending schema changes before trying to insert rows.
        await dbContext.Database.MigrateAsync();

        // Avoid adding another 10,000 rows if the command is run again.
        var existingSampleCount = await dbContext.WorkItems.CountAsync(
            item => item.Title.StartsWith(SampleTitlePrefix));

        if (existingSampleCount > 0)
        {
            Console.WriteLine(
                $"Found {existingSampleCount:N0} sample rows; leaving them unchanged.");
            return;
        }

        // A fixed seed makes this random-looking dataset reproducible for learning.
        var random = new Random(2026);
        var sampleItems = Enumerable.Range(1, SampleCount)
            .Select(index => new WorkItem(
                $"{SampleTitlePrefix}{index:00000} - {Activities[random.Next(Activities.Length)]}",
                random.Next(2) == 1))
            .ToArray();

        // AddRange stages all rows; one SaveChangesAsync writes them in a database transaction.
        dbContext.WorkItems.AddRange(sampleItems);
        await dbContext.SaveChangesAsync();

        var totalCount = await dbContext.WorkItems.CountAsync();
        Console.WriteLine(
            $"Added {SampleCount:N0} sample rows. The database now contains {totalCount:N0} work items.");
    }
}
