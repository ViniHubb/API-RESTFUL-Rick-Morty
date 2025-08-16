using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.Records;
using RickAndMortyService.Interfaces;

namespace RickAndMorty.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService _locationService;
        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;

        }
        [HttpGet]
        [Route("GetAll")]
        [AllowAnonymous]
        public async Task<ActionResult<LocationResponseDTO>> GetAllLocations()
        {
            LocationResponseDTO response = await _locationService.GetAllLocations();
            if (response.Error)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        [HttpGet("GetId")]
        [Authorize]
        public async Task<ActionResult<LocationResponseDTO>> GetLocationById(int id)
        {
            LocationResponseDTO response = await _locationService.GetLocationById(id);
            if (response.Error)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        [HttpPost("Create")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult> CreateLocation(LocationRecord chartacterNew)
        {
            LocationResponseDTO response = await _locationService.CreateLocation(chartacterNew);
            if (response.Error)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }
        [HttpDelete("Delete")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<LocationResponseDTO>> DeleteLocation(int id)
        {
            LocationResponseDTO response = await _locationService.DeleteLocation(id);
            if (response.Error)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        [HttpPatch("Update")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<LocationResponseDTO>> UpdateLocation(LocationRecord chartacterNew)
        {
            LocationResponseDTO response = await _locationService.UpdateLocation(chartacterNew);
            if (response.Error)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }
    }
}