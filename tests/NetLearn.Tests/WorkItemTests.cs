using NetLearn.Models;

namespace NetLearn.Tests;

public sealed class WorkItemTests
{
    [Fact]
    public void Create_trims_whitespace_at_the_edges_and_preserves_internal_whitespace()
    {
        var item = new WorkItem(" \tReview  the work \n");

        Assert.Equal("Review  the work", item.Title);
    }

    [Fact]
    public void Create_rejects_a_null_title()
    {
        Assert.Throws<ArgumentNullException>(() => new WorkItem(null!));
    }

    [Fact]
    public void Create_rejects_a_title_that_is_empty_after_trimming()
    {
        var exception = Assert.Throws<ArgumentException>(() => new WorkItem(" \t \n"));

        Assert.Equal("title", exception.ParamName);
    }

    [Fact]
    public void Update_trims_whitespace_at_the_edges_and_preserves_internal_whitespace()
    {
        var item = new WorkItem("Initial title");

        item.Update(" \tReview  the work \n", isComplete: true);

        Assert.Equal("Review  the work", item.Title);
        Assert.True(item.IsComplete);
    }

    [Fact]
    public void Update_rejects_an_empty_title_without_changing_the_work_item()
    {
        var item = new WorkItem("Existing title", isComplete: false);

        Assert.Throws<ArgumentException>(() => item.Update(" \t ", isComplete: true));

        Assert.Equal("Existing title", item.Title);
        Assert.False(item.IsComplete);
    }

    [Fact]
    public void Update_rejects_a_null_title_without_changing_the_work_item()
    {
        var item = new WorkItem("Existing title", isComplete: false);

        Assert.Throws<ArgumentNullException>(() => item.Update(null!, isComplete: true));

        Assert.Equal("Existing title", item.Title);
        Assert.False(item.IsComplete);
    }

    [Fact]
    public void Create_allows_nonblank_titles_longer_than_the_http_limit()
    {
        var item = new WorkItem(new string('x', 121));

        Assert.Equal(121, item.Title.Length);
    }
}
