using Microsoft.Extensions.Logging;
using PhotoBlog.Services;
using PhotoBlog.ViewModels;

namespace PhotoBlog;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        string databasePath = Path.Combine(FileSystem.AppDataDirectory, "photoblog.db3");
        builder.Services.AddSingleton<IPostRepository>(
            _ => new SqlitePostRepository(databasePath));

        builder.Services.AddSingleton<GalleryViewModel>();
        builder.Services.AddSingleton<MainPage>();
        builder.Services.AddSingleton<NewPostViewModel>();
        builder.Services.AddSingleton<NewPostPage>();
        builder.Services.AddSingleton<NewPostViewModel>();
        builder.Services.AddSingleton<NewPostPage>();

        return builder.Build();
    }
}