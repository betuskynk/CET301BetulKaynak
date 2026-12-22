using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PhotoBlog.Models;
using PhotoBlog.Services;
using SQLite;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace PhotoBlog.ViewModels;

public partial class GalleryViewModel : ObservableObject
{
    private readonly IPostRepository _repository;
    private IReadOnlyList<Post> _allPosts = [];

    public ObservableCollection<Post> Posts { get; } = [];

    [ObservableProperty]
    private Post? _selectedPost;

    [ObservableProperty]
    private bool _isDetailOpen;

    [ObservableProperty]
    private string _searchText = "";

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusMessage = "";

    public GalleryViewModel(IPostRepository repository)
    {
        _repository = repository;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            _allPosts = await _repository.GetAllAsync();
            ShowPosts();
        }
        catch (SQLiteException ex)
        {
            StatusMessage = "Yazılar açılamadı. Uygulamayı yeniden başlatmayı dene.";
            Debug.WriteLine(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void Close()
    {
        SelectedPost = null;
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedPost is null) return;

        try
        {
            await _repository.DeleteAsync(SelectedPost.Id);
            SelectedPost = null;
            await LoadAsync();
        }
        catch (SQLiteException ex)
        {
            SelectedPost = null;
            StatusMessage = "Yazı silinemedi. Tekrar dene.";
            Debug.WriteLine(ex);
        }
    }

    // Listeden bir yazı seçilince detay açılır, seçim kalkınca kapanır
    partial void OnSelectedPostChanged(Post? value)
    {
        IsDetailOpen = value is not null;
    }

    partial void OnSearchTextChanged(string value)
    {
        ShowPosts();
    }

    private void ShowPosts()
    {
        Posts.Clear();
        foreach (var post in _allPosts.Where(Matches))
            Posts.Add(post);

        StatusMessage = $"{Posts.Count} yazı";
    }

    private bool Matches(Post post)
    {
        if (string.IsNullOrWhiteSpace(SearchText)) return true;

        return post.Title.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase)
            || post.Category.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase);
    }
}