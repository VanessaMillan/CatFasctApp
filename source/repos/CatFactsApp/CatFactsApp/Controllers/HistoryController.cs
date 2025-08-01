using CatFactsApp.Gif.Services;
using Microsoft.AspNetCore.Mvc;

namespace CatFactsApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HistoryController : Controller
    {
        private readonly IHistoryService _historyService;

        public HistoryController(IHistoryService historyService)
        {
            _historyService = historyService;
        }

        [HttpGet]
        [Route("ConsultarHistory")]

        public async Task<IActionResult> GetHistory()
        {
            var result = await _historyService.GetHistory();
            return Ok(result);
        }
    }
}
