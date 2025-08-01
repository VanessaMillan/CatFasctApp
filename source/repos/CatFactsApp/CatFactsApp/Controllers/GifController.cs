using CatFactsApp.Gif.Services;
using Microsoft.AspNetCore.Mvc;

namespace CatFactsApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GifController : ControllerBase
    {
        private readonly IGifService _gifService;

        public GifController(IGifService gifService)
        {
            _gifService = gifService;
        }

        [HttpGet]
        [Route("GenerarGif")]
        
        public async Task<IActionResult> GetGif()
        {
            var result = await _gifService.GetGif();
            return Ok(result);
        }
    }
}
