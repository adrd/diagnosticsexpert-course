using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Whois;

namespace whoisit.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WhoisController : ControllerBase
    {
        private readonly ILogger<WhoisController> _logger;

        public WhoisController(ILogger<WhoisController> logger)
        {
            this._logger = logger;
        }

        [HttpGet("{query}")]
        public async Task<IActionResult> GetAsync(string query)
        {
            if (string.IsNullOrEmpty(query))
            {
                return this.BadRequest();
            }

            this._logger.LogInformation("Starting whois for {0}", query);
            WhoisLookup lookup = new WhoisLookup();
            WhoisResponse result = await lookup.LookupAsync(query);

            this._logger.LogInformation("Whois query for {0} completed with status {1}", query, result.Status);
            return this.Ok(result.Content);
        }
    }
}
