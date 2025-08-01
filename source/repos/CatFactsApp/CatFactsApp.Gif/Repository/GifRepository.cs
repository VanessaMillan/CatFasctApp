using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace CatFactsApp.Gif.Repository
{
    public class GifRepository : IGifRepository
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GifRepository(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["ApiKey"];
        }

        public async Task<string?> GetGifUrlAsync(string query)
        {
            var url = $"https://api.giphy.com/v1/gifs/search?api_key={_apiKey}&q={query}&limit=1&offset=0&rating=g&lang=en";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            using var json = JsonDocument.Parse(content);

            var gifUrl = json.RootElement
                .GetProperty("data")[0]
                .GetProperty("images")
                .GetProperty("original")
                .GetProperty("url")
                .GetString();

            return gifUrl;
        }
    }

}
