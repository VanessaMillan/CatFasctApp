
namespace CatFactsApp.Gif.Repository
{
    public interface IGifRepository
    {
        Task<string?> GetGifUrlAsync(string query);
    }
}
