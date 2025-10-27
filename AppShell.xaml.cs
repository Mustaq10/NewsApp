namespace NewsApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(Pages.NewsDetailPage), typeof(Pages.NewsDetailPage));
    }
}
