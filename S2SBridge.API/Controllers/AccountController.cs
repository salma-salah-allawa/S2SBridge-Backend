using MediatR;
using Microsoft.AspNetCore.Mvc;
using S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterFounder;
using S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterStudent;

namespace S2SBridge.API.Controllers
{
    public sealed class AccountController:ApiBaseController
    {
        private readonly ISender _sender;

        public AccountController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost("register/founder")]
        public async Task<ActionResult<Guid>> RegisterFounder([FromBody] RegisterFounderCommand command,CancellationToken cancellationToken)
        {
            var result = await _sender.Send(command,cancellationToken);

            if (!result.IsSuccess)
                return ToActionResult(result);

            return StatusCode(StatusCodes.Status201Created,result.Value);
        }
        [HttpPost("register/student")]
        public async Task<ActionResult<Guid>> RegisterStudent([FromBody] RegisterStudentCommand command,CancellationToken cancellationToken)
        {
            var result = await _sender.Send(command,cancellationToken);

            if (!result.IsSuccess)
                return ToActionResult(result);

            return StatusCode(StatusCodes.Status201Created,result.Value);
        }
    }
}

