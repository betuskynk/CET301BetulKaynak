using PhotoBlog.Models;

namespace PhotoBlog.Services;

public interface IPostRepository
{
    Task<IReadOnlyList<Post>> GetAllAsync();
    Task AddAsync(Post post);
    Task DeleteAsync(int id);
}