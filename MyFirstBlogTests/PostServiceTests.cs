using Microsoft.EntityFrameworkCore;
using MyFirstBlog.Dtos;
using MyFirstBlog.Helpers;
using MyFirstBlog.Services;
using NUnit.Framework;

namespace MyFirstBlogTests;

public class PostServiceTests
{
    private DataContext _context = default!;
    private PostService _service = default!;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<DataContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new DataContext(options);
        _service = new PostService(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    [Test]
    public void CreatePost_WithValidData_SavesPostAndReturnsSuccess()
    {
        var request = new CreatePostDto { Title = "some title", Description = "some content" };

        var result = _service.CreatePost(request);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Post!.Title, Is.EqualTo("some title"));
        Assert.That(result.Post!.Description, Is.EqualTo("some content"));
        Assert.That(result.Post!.Slug, Is.EqualTo("some-title"));
        Assert.That(_context.Posts.Count(), Is.EqualTo(1));
    }

    [Test]
    public void CreatePost_WithBlankTitle_ReturnsValidationErrorAndDoesNotSave()
    {
        var request = new CreatePostDto { Title = "", Description = "some content" };

        var result = _service.CreatePost(request);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Errors, Is.EquivalentTo(new[] { "Title cannot be blank" }));
        Assert.That(_context.Posts.Count(), Is.EqualTo(0));
    }

    [Test]
    public void CreatePost_WithWhitespaceOnlyTitle_ReturnsValidationError()
    {
        var request = new CreatePostDto { Title = "   ", Description = "some content" };

        var result = _service.CreatePost(request);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Errors, Is.EquivalentTo(new[] { "Title cannot be blank" }));
    }
}
