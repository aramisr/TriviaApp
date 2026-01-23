using Microsoft.AspNetCore.Mvc;
using TriviaApp.Application.Interfaces.Services;

namespace TriviaApp.API.Controllers
{
    [ApiController]
    [Route("api/Ranking")]
    public class RankingController : ControllerBase
    {
        private readonly IRankingService _rankingService;

        public RankingController(IRankingService rankingService)
        {
            _rankingService = rankingService;
        }

        [HttpGet("GetRanking")]
        public async Task<IActionResult> GetRanking()
        {
            var ranking = await _rankingService.GetRankingAsync();
            return Ok(ranking);
        }
    }
}
