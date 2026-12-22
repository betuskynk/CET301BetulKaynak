using SQLite;

namespace PhotoBlog.Models;

[Table("posts")]
public class Post
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(80)]
    public string Title { get; set; } = "";

    [NotNull]
    public string PhotoFile { get; set; } = "";

    [MaxLength(30)]
    public string Category { get; set; } = "";

    public string Text { get; set; } = "";

    public string Lesson { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Ignore]
    public string Info => $"{Category} · {CreatedAt.ToLocalTime():dd.MM.yyyy}";
}