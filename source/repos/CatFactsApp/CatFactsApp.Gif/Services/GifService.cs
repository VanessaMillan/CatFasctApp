using CatFactsApp.Gif.Dto;
using CatFactsApp.Gif.Entities;
using CatFactsApp.Gif.Errors;
using CatFactsApp.Gif.Repository;
using CatFactsApp.Integration.Facts.Query;
using CatFactsApp.SharedKernel;
using MediatR;

namespace CatFactsApp.Gif.Services
{
    public class GifService : IGifService
    {
        private readonly ISender _sender;
        private readonly IGifRepository _repo;
        private readonly IHistoryRepository _history;

        public GifService(ISender sender, IGifRepository repo, IHistoryRepository history)
        {
            _sender = sender;
            _repo = repo;
            _history = history;
        }
        public async Task<Result<GifDto>> GetGif()
        {
            List<SharedKernel.Error> errors = new List<SharedKernel.Error>();
            IEnumerable<string> words = new List<string>();
            string queryWords = string.Empty;

            var fact = await _sender.Send(new FactGetQuery());
            if (fact.IsFailure)
            {
                return Result.Failure<GifDto>(fact.Errors);
            }
            else
            {
                 words = fact.Value.Split(' ').Take(3);
                 queryWords = string.Join(" ", words);
            }

            var gifUrl = await _repo.GetGifUrlAsync(queryWords);
            if (gifUrl == null) 
            {
                errors.Add(GifError.GifNotFound);
                return Result.Failure<GifDto>(errors);
            }

            var history = new History
            {
                FactText = fact.Value,
                QueryWords = queryWords,
                GifUrl = gifUrl ?? "No gif found"
            };

            await _history.SaveHistory(history);

            var result = new GifDto
            {
                Fact = fact.Value,
                QueryWords = queryWords,
                GifUrl = gifUrl ?? "No gif found"
            };

            return Result.Success(result);
        }
    }
}
