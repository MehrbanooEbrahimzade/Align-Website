using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Align.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseApiController : ControllerBase
    {
        private IMediator _mediator;

        protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetService<IMediator>();

        [NonAction]
        public IActionResult OkResult(string message)
        {
            return Ok(new ResponseMessage(message, null));
        }

        [NonAction]
        public IActionResult OkResult(string message, object content)
        {
            return Ok(new ResponseMessage(message, content));
        }

        [NonAction]
        public IActionResult BadReq(string message)
        {
            return BadRequest(new ResponseMessage(message, null));
        }

        [NonAction]
        public IActionResult BadReq(string message, object content)
        {
            return BadRequest(new ResponseMessage(message, content));
        }
        public class ResponseMessage
        {
            public string Message { get; set; }

            public object Content { get; set; }

            public ResponseMessage(string message, object content)
            {
                Message = message;
                Content = content;
            }

        }
        public static class ApiMessage
        {
            public const string Ok = "عملیات با موفقیت انجام شد ";
            public const string Error = "خطا! ";
            public const string IsNull = "خالی! ";
            public const string BadRequest = "عملیات با خطا مواجه شد";
            public const string WrongInformation = "اطلاعات نامعتبراست";
        }
    }
}