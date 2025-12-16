using Application.Commands.User;
using Microsoft.AspNetCore.Mvc;

namespace Align.Controllers
{
    [ApiController]
    public class UserController : BaseApiController
    {
        [HttpPost("login")]
        public async Task<IActionResult> LogIn(LogInCommand command)
        {
            return OkResult(ApiMessage.Ok, await Mediator.Send(command));
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterCommand command)
        {
            return OkResult(ApiMessage.Ok,await Mediator.Send(command));
        }
    }
}