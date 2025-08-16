using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RickAndMortyDomain.ExternalApi;
using RickAndMortyExternalApi.Interfaces;

namespace RickAndMorty.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExternalApiController : ControllerBase
    {
        private readonly IExternalApiService _externalApiService;
        public ExternalApiController(IExternalApiService externalApiService)
        {
            _externalApiService = externalApiService;
        }
        [HttpGet("Character")]
        [Authorize]
        public async Task<ActionResult<ExternalApiCharacterResponse>> GetCharacter(string? name, int page, bool expand)
        {
            ExternalApiCharacterResponse result = await _externalApiService.GetCharacter(name, page, expand);
            if (result.Error)
            {
                return NotFound("There is nothing here");
            }
            return Ok(result);
        }
        [HttpGet("Location")]
        [Authorize]
        public async Task<ActionResult<ExternalApiLocationResponse>> GetLocation(string? name, int page, bool expand)
        {
            ExternalApiLocationResponse result = await _externalApiService.GetLocation(name, page, expand);
            if (result.Error)
            {
                return NotFound("There is nothing here");
            }
            return Ok(result);
        }
    }
}