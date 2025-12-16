using Application.Commands.Person;
using Application.Queries.Person;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Align.Controllers
{
    public class PeopleController : BaseApiController
    {
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreatePersonCommand command)
        {
            return OkResult(ApiMessage.Ok, await Mediator.Send(command));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return OkResult(ApiMessage.Ok, await Mediator.Send(new GetAllPeopleQuery()));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            return OkResult(ApiMessage.Ok, await Mediator.Send(new GetPersonByIdQuery { Id = id }));
        }

        [Authorize]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            return OkResult(ApiMessage.Ok, await Mediator.Send(new DeletePersonByIdCommand { Id = id }));
        }

        [Authorize]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdatePersonCommand command)
        {
            if (id != Guid.Empty)
            {
                command.Id = id;
            }

            return OkResult(ApiMessage.Ok, await Mediator.Send(command));
        }
    }
}