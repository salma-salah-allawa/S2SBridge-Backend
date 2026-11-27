using MediatR;
using S2SBridge.Application.Common.Results;

namespace S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterStudent
{
    public sealed record RegisterStudentCommand(string FullName,string Email,string Password,string ConfirmPassword,string University,string Major) : IRequest<ResultT<Guid>>;
}
