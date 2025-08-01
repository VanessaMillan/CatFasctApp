using CatFactsApp.Gif.Entities;
using CatFactsApp.Gif.Repository;
using CatFactsApp.SharedKernel;

namespace CatFactsApp.Gif.Services
{
    public class HistoryService : IHistoryService
    {
        private readonly IHistoryRepository _repo;

        public HistoryService(IHistoryRepository repo)
        {
            _repo = repo;
        }
        public async Task<Result<ICollection<History>>> GetHistory()
        {
            var result = await _repo.GetHistoryAsync();
            return Result.Success(result);
        }
    }
}
