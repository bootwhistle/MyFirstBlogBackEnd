namespace MyFirstBlog.Dtos;

public record CreatePostResponseDto {
    public Guid Id { get; init; }
    public string Title { get; init; } = default!;
    public string Description { get; init; } = default!;
    public string Slug { get; init; } = default!;
}
