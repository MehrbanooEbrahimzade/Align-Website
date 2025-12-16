using Application.Commands.AboutUs;
using Application.Queries.AboutUs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Align.Controllers;

public class AboutUsController : BaseApiController
{
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Update(UpdateAboutUsCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await Mediator.Send(new ShowAboutUsQuery()));
    }
}