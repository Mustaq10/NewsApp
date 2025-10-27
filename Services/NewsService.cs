using System.Net.Http;
using System.Text.Json;
using NewsApp.Models;

namespace NewsApp.Services;

public class NewsService
{
    private readonly string apiKey = "6e320a57ea875e889f179883a8c30146"; // replace with your GNews key
    private readonly HttpClient httpClient = new();

    public async Task<List<NewsArticle>> GetNewsAsync()
    {
        string url = $"https://gnews.io/api/v4/top-headlines?category=general&lang=en&country=us&max=10&apikey=6e320a57ea875e889f179883a8c30146";

        try
        {
            var response = await httpClient.GetStringAsync(url);
            using var doc = JsonDocument.Parse(response);
            var articles = new List<NewsArticle>();

            if (doc.RootElement.TryGetProperty("articles", out var articlesArray))
            {
                foreach (var item in articlesArray.EnumerateArray())
                {
                    articles.Add(new NewsArticle
                    {
                        Title = item.GetProperty("title").GetString(),
                        Description = item.GetProperty("description").GetString(),
                        Url = item.GetProperty("url").GetString(),
                        Image = item.GetProperty("image").GetString(),
                        PublishedAt = DateTime.TryParse(item.GetProperty("publishedAt").GetString(), out var date) ? date : DateTime.Now,
                        Content = item.GetProperty("content").GetString()
                    });
                }
            }

            return articles;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching news: {ex.Message}");
            return new List<NewsArticle>();
        }
    }
}
