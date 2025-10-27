using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class MainPage : ContentPage
{
    private readonly NewsService newsService = new();

    public MainPage()
    {
        InitializeComponent();
        LoadNews();
    }

    private async void LoadNews()
    {
        var articles = await newsService.GetNewsAsync();

        LoadingIndicator.IsRunning = false;
        LoadingIndicator.IsVisible = false;
        NewsCollection.IsVisible = true;

        NewsCollection.ItemsSource = articles;
    }

    private async void OnNewsSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is NewsArticle selectedArticle)
        {
            await Shell.Current.GoToAsync(nameof(NewsDetailPage), true,
                new Dictionary<string, object> { ["article"] = selectedArticle });
        }
        ((CollectionView)sender).SelectedItem = null;
    }
}
