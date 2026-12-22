using PhotoBlog.ViewModels;

namespace PhotoBlog;

public partial class NewPostPage : ContentPage
{
    public NewPostPage(NewPostViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}