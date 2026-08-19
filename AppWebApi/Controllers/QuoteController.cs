using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

using Seido.Utilities.SeedGenerator;

namespace AppWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class QuoteController : Controller
    {
        readonly ILogger<QuoteController> _logger;
        readonly IWebHostEnvironment _environment;
        readonly SeedGenerator _seeder = new SeedGenerator();

        public QuoteController(ILogger<QuoteController> logger, IWebHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        [HttpGet]
        [ActionName("Seed")]
        [ProducesResponseType(typeof(IEnumerable<SeededQuote>), 200)]
        public IActionResult Seed()
        {
            try
            {
                var seedInfo = _seeder.AllQuotes;
                _logger.LogInformation("Seed endpoint called at {Time}", DateTime.UtcNow);
                return Ok(seedInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving seed information");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [ActionName("RandomQuote")]
        [ProducesResponseType(typeof(SeededQuote), 200)]
        public IActionResult RandomQuote()
        {
            try
            {
                var randomQuote = _seeder.AllQuotes;
                var rnd = new Random();
                var randomIndex = rnd.Next(randomQuote.Count);
                _logger.LogInformation("RandomQuote endpoint called at {Time}", DateTime.UtcNow);
                return Ok(randomQuote[randomIndex]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving random quote");
                return BadRequest(ex.Message);
            }
        }
    }   
}