using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RickAndMortyDomain.User;
using RickAndMortyService.Interfaces;

namespace RickAndMorty.Controllers
{
    [ApiController]
    [Route("api/Authentication")]
    public class LoginController : ControllerBase
    {
        private readonly IUserService _userService;
        public LoginController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        [Route("Login")]
        [AllowAnonymous]
        public async Task<ActionResult<string>> Authenticate(UserSchema model)
        {
            string? UserKey = await _userService.GetUserUK(model.Name, model.Password);

            return UserKey;
        }
    }
}
