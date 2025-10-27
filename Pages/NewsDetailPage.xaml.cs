using NewsApp.Models;

namespace NewsApp.Pages;

[QueryProperty(nameof(Article), "article")]
public partial class NewsDetailPage : ContentPage
{
    private NewsArticle _article;

    public NewsArticle Article
    {
        get => _article;
        set
        {
            _article = value;
            LoadArticle();
        }
    }

    public NewsDetailPage()
    {
        InitializeComponent();
    }

    private void LoadArticle()
    {
        if (_article == null) return;

        TitleLabel.Text = _article.Title;
        ContentLabel.Text = _article.Description ?? _article.Content;
        PublishedLabel.Text = $"Published on: {_article.PublishedAt:MMM dd, yyyy}";
        NewsImage.Source = _article.Image;
    }

    private async void OnReadMoreClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(_article.Url))
            await Launcher.OpenAsync(_article.Url);
    }
}
