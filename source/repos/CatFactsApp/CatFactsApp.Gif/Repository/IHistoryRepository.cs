
using CatFactsApp.Gif.Entities;

namespace CatFactsApp.Gif.Repository
{
    public interface IHistoryRepository
    {
        Task<ICollection<History>> GetHistoryAsync();
        Task SaveHistory(History history);
    }
}
