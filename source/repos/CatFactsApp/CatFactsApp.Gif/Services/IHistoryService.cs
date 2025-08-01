using CatFactsApp.Gif.Entities;
using CatFactsApp.SharedKernel;

namespace CatFactsApp.Gif.Services
{
    public interface IHistoryService
    {
        Task<Result<ICollection<History>>> GetHistory();
    }
}
