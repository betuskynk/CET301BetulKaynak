using PhotoBlog.ViewModels;

namespace PhotoBlog;

public partial class MainPage : ContentPage
{
    private readonly GalleryViewModel _viewModel;

    public MainPage(GalleryViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}