using PhotoBlog.Models;
using SQLite;

namespace PhotoBlog.Services;

public class SqlitePostRepository : IPostRepository
{
    private readonly string _databasePath;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private SQLiteAsyncConnection? _connection;

    public SqlitePostRepository(string databasePath)
    {
        _databasePath = databasePath;
    }

    public async Task<IReadOnlyList<Post>> GetAllAsync()
    {
        var db = await ConnectAsync();
        return await db.Table<Post>()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(Post post)
    {
        var db = await ConnectAsync();
        await db.InsertAsync(post);
    }

    public async Task DeleteAsync(int id)
    {
        var db = await ConnectAsync();
        await db.DeleteAsync<Post>(id);
    }

    // Veritabanını ilk ihtiyaçta, bir kere açar
    private async Task<SQLiteAsyncConnection> ConnectAsync()
    {
        if (_connection is not null) return _connection;

        await _gate.WaitAsync();
        try
        {
            if (_connection is not null) return _connection;

            var connection = new SQLiteAsyncConnection(_databasePath);
            await connection.CreateTableAsync<Post>();
            await SeedIfEmptyAsync(connection);

            _connection = connection;
            return _connection;
        }
        finally
        {
            _gate.Release();
        }
    }

    // Tablo boşsa örnek yazıları ekler
    private static async Task SeedIfEmptyAsync(SQLiteAsyncConnection db)
    {
        int existing = await db.Table<Post>().CountAsync();
        if (existing > 0) return;

        await db.InsertAllAsync(new[]
        {
            new Post
            {
                Title = "Beyaz çizgiler",
                PhotoFile = "foto4.jpg",
                Category = "Mimari",
                Text = "Binanın keskin çizgileri ilk bakışta kâğıttan katlanmış gibi duruyor.",
                Lesson = "Az renk olunca göz şekillere ve gölgelere odaklanıyor.",
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            },
            new Post
            {
                Title = "Binaların arasında",
                PhotoFile = "foto2.jpg",
                Category = "Sokak",
                Text = "Yüksek binalar arasında kalan sokak, şehrin ne kadar büyük olduğunu hissettiriyor.",
                Lesson = "İki yandaki binalar çerçeve gibi çalışıp bakışı ortaya topluyor.",
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new Post
            {
                Title = "Dağlarda ışık",
                PhotoFile = "foto6.jpg",
                Category = "Doğa",
                Text = "Güneş alçaktayken bütün vadi sıcak bir renge bürünmüş.",
                Lesson = "Güneş alçaktayken ışık yumuşak oluyor ve manzaraya derinlik katıyor.",
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            }
        });
    }
}