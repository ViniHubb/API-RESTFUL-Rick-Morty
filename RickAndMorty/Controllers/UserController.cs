using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.Records;
using RickAndMortyService.Interfaces;

namespace RickAndMorty.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("GetId")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<UserDTO>> GetUserById(int id)
        {
            UserDTO response = await _userService.GetUserById(id);
            if (response.Error)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        [HttpPost("Create")]
        [AllowAnonymous]
        public async Task<ActionResult<UserDTO>> CreateUser(UserRecord chartacterNew)
        {
            UserDTO response = await _userService.CreateUser(chartacterNew);
            if (response.Error)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }
        [HttpDelete("Delete")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<UserDTO>> DeleteUsers(int id)
        {
            UserDTO response = await _userService.DeleteUser(id);
            if (response.Error)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        [HttpPatch("Update")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<UserDTO>> UpdateUsers(UserRecord chartacterNew)
        {
            UserDTO response = await _userService.UpdateUser(chartacterNew);
            if (response.Error)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }
    }
}