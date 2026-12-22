using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PhotoBlog.Models;
using PhotoBlog.Services;
using SQLite;
using System.Diagnostics;

namespace PhotoBlog.ViewModels;

public partial class NewPostViewModel : ObservableObject
{
    private readonly IPostRepository _repository;

    // Resources/Images klasöründeki fotoğraflar
    public List<string> Photos { get; } =
    [
        "foto1.jpg", "foto2.jpg", "foto3.jpg",
        "foto4.jpg", "foto5.jpg", "foto6.jpg"
    ];

    public List<string> Categories { get; } = ["Doğa", "Sokak", "Portre", "Mimari"];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _title = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string? _selectedPhoto;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string? _selectedCategory;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _text = "";

    [ObservableProperty]
    private string _lesson = "";

    [ObservableProperty]
    private string _statusMessage = "";

    public NewPostViewModel(IPostRepository repository)
    {
        _repository = repository;
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        var post = new Post
        {
            Title = Title.Trim(),
            PhotoFile = SelectedPhoto ?? "",
            Category = SelectedCategory ?? "",
            Text = Text.Trim(),
            Lesson = Lesson.Trim()
        };

        try
        {
            await _repository.AddAsync(post);
            ClearForm();
            StatusMessage = "Yazı kaydedildi. Fotoğraflar sekmesinde görebilirsin.";
        }
        catch (SQLiteException ex)
        {
            StatusMessage = "Yazı kaydedilemedi. Tekrar dene.";
            Debug.WriteLine(ex);
        }
    }

    private bool CanSave() =>
        !string.IsNullOrWhiteSpace(Title)
        && !string.IsNullOrWhiteSpace(Text)
        && SelectedPhoto is not null
        && SelectedCategory is not null;

    private void ClearForm()
    {
        Title = "";
        Text = "";
        Lesson = "";
        SelectedPhoto = null;
        SelectedCategory = null;
    }
}