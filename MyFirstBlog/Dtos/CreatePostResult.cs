#nullable enable
namespace MyFirstBlog.Dtos;

public record CreatePostResult {
    public bool Success { get; init; }
    public CreatePostResponseDto? Post { get; init; }
    public IEnumerable<string> Errors { get; init; } = Array.Empty<string>();

    public static CreatePostResult SuccessResult(CreatePostResponseDto post) =>
        new() { Success = true, Post = post };

    public static CreatePostResult Failure(IEnumerable<string> errors) =>
        new() { Success = false, Errors = errors };
}
