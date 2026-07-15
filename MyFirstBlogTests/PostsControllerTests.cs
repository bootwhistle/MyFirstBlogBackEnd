using Microsoft.AspNetCore.Mvc;
using Moq;
using MyFirstBlog.Controllers;
using MyFirstBlog.Dtos;
using MyFirstBlog.Services;
using NUnit.Framework;

namespace MyFirstBlogTests;

public class PostsControllerTests
{
    private Mock<IPostService> _postService = default!;
    private PostsController _controller = default!;

    [SetUp]
    public void Setup()
    {
        _postService = new Mock<IPostService>();
        _controller = new PostsController(_postService.Object);
    }

    [Test]
    public void CreatePost_WithValidData_Returns201WithPost()
    {
        var request = new CreatePostDto { Title = "some title", Description = "some content" };
        var savedPost = new CreatePostResponseDto
        {
            Id = Guid.NewGuid(),
            Title = "some title",
            Description = "some content",
            Slug = "some-title",
        };
        _postService
            .Setup(s => s.CreatePost(request))
            .Returns(CreatePostResult.SuccessResult(savedPost));

        var result = _controller.CreatePost(request);

        var objectResult = result as ObjectResult;
        Assert.That(objectResult, Is.Not.Null);
        Assert.That(objectResult!.StatusCode, Is.EqualTo(201));

        var body = objectResult.Value!;
        var postProperty = body.GetType().GetProperty("post");
        Assert.That(postProperty, Is.Not.Null);

        var post = postProperty!.GetValue(body)!;
        Assert.That(post.GetType().GetProperty("Title")!.GetValue(post), Is.EqualTo("some title"));
        Assert.That(post.GetType().GetProperty("Description")!.GetValue(post), Is.EqualTo("some content"));
    }

    [Test]
    public void CreatePost_WithBlankTitle_Returns400WithErrors()
    {
        var request = new CreatePostDto { Title = "", Description = "some content" };
        _postService
            .Setup(s => s.CreatePost(request))
            .Returns(CreatePostResult.Failure(new[] { "Title cannot be blank" }));

        var result = _controller.CreatePost(request);

        var objectResult = result as ObjectResult;
        Assert.That(objectResult, Is.Not.Null);
        Assert.That(objectResult!.StatusCode, Is.EqualTo(400));

        var body = objectResult.Value!;
        var errorsProperty = body.GetType().GetProperty("errors");
        Assert.That(errorsProperty, Is.Not.Null);

        var errors = errorsProperty!.GetValue(body) as IEnumerable<string>;
        Assert.That(errors, Is.EquivalentTo(new[] { "Title cannot be blank" }));
    }
}
