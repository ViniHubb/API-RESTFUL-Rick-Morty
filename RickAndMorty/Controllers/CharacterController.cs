using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.Records;
using RickAndMortyService.Interfaces;

namespace RickAndMorty.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CharacterController : ControllerBase
    {
        private readonly ICharacterService _characterService;
        public CharacterController(ICharacterService characterService)
        {
            _characterService = characterService;

        }
        [HttpGet("GetAll")]
        [AllowAnonymous]
        public async Task<ActionResult<CharacterResponseDTO>> GetAllCharacters()
        {
            CharacterResponseDTO response = await _characterService.GetAllCharacters();
            if (response.Error)
            {
                return NotFound(response.Message);
            }
            return Ok(response);
        }
        [HttpGet("GetId")]
        [Authorize]
        public async Task<ActionResult<CharacterResponseDTO>> GetCharacterById(int id)
        {
            CharacterResponseDTO response = await _characterService.GetCharacterById(id);
            if (response.Error)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        [HttpPost("Create")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<CharacterResponseDTO>> CreateCharacter(CharacterRecord chartacterNew)
        {
            CharacterResponseDTO response = await _characterService.CreateCharacter(chartacterNew);
            if (response.Error)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }
        [HttpDelete("Delete")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<CharacterResponseDTO>> DeleteCharacters(int id)
        {
            CharacterResponseDTO response = await _characterService.DeleteCharacter(id);
            if (response.Error)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        [HttpPatch("Update")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<CharacterResponseDTO>> UpdateCharacters(CharacterRecord chartacterNew)
        {
            CharacterResponseDTO response = await _characterService.UpdateCharacter(chartacterNew);
            if (response.Error)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }
    }
}