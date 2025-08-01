using CatFactsApp.Fact.Entities;
using System.Text.Json;

namespace CatFactsApp.Fact.Repository
{
    public class CatFactRepository : ICatFactRepository
    {
        private readonly HttpClient _httpClient;

        public CatFactRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CatFact> GetRandomFactAsync()
        {
            var response = await _httpClient.GetAsync("https://catfact.ninja/fact");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<CatFact>(content);

            return result;
        }
    }
}
