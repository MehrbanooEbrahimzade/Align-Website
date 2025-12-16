using Application.Commands.Email;
using Microsoft.AspNetCore.Mvc;

namespace Align.Controllers
{
    public class EmailsController : BaseApiController
    {
        [HttpPost]
        public async Task<IActionResult> SendEmail(SendMessageCommand command)
        {
            return Ok(await Mediator.Send(command));

        }
    }
}
