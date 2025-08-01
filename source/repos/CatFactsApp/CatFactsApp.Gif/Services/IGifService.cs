using CatFactsApp.Gif.Dto;
using CatFactsApp.SharedKernel;

namespace CatFactsApp.Gif.Services
{
    public interface IGifService
    {
        Task<Result<GifDto>> GetGif();
    }
}
