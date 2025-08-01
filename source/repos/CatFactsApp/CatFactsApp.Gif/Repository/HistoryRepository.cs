using CatFactsApp.Gif.Data;
using CatFactsApp.Gif.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatFactsApp.Gif.Repository
{
    public class HistoryRepository : IHistoryRepository
    {
        private readonly GifDbContext _context;

        public HistoryRepository(GifDbContext context)
        {
            _context = context;
        }

        public async Task SaveHistory(History history)
        {
            _context.History.Add(history);
            await _context.SaveChangesAsync();
        }

        public async Task<ICollection<History>> GetHistoryAsync()
        {
            return await _context.History
                .OrderByDescending(h => h.SearchDate)
                .ToListAsync();
        }
    }

}
