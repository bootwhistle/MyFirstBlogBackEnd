namespace MyFirstBlog.Services;

using MyFirstBlog.Helpers;
using MyFirstBlog.Entities;
using System.Text.RegularExpressions;
using MyFirstBlog.Dtos;

public interface IPostService
{
    IEnumerable<PostDto> GetPosts();
    PostDto GetPost(String slug);
    CreatePostResult CreatePost(CreatePostDto request);
}

public class PostService : IPostService
{
    private DataContext _context;

    public PostService(DataContext context)
    {
        _context = context;
    }

    public IEnumerable<PostDto> GetPosts()
    {
        return _context.Posts.Select(post => post.AsDto());
    }

    public PostDto GetPost(string slug)
    {
        return getPost(slug).AsDto();
    }

    private Post getPost(string slug)
    {
        return _context.Posts.Where(a=>a.Slug==slug.ToString()).SingleOrDefault();
    }

    public CreatePostResult CreatePost(CreatePostDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return CreatePostResult.Failure(new[] { "Title cannot be blank" });
        }

        var post = new Post
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Slug = generateUniqueSlug(request.Title),
            Body = request.Description,
            CreatedDate = DateTime.UtcNow,
        };

        _context.Posts.Add(post);
        _context.SaveChanges();

        var response = new CreatePostResponseDto
        {
            Id = post.Id,
            Title = post.Title,
            Description = post.Body,
            Slug = post.Slug,
        };

        return CreatePostResult.SuccessResult(response);
    }

    private string generateUniqueSlug(string title)
    {
        var baseSlug = SlugHelper.GenerateSlug(title);
        var slug = baseSlug;
        var suffix = 1;

        while (_context.Posts.Any(p => p.Slug == slug))
        {
            suffix++;
            slug = $"{baseSlug}-{suffix}";
        }

        return slug;
    }
}
