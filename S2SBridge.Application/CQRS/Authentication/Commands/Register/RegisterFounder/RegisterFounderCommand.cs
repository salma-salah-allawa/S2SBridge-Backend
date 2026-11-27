using MediatR;
using S2SBridge.Application.Common.Results;

namespace S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterFounder
{
    public sealed record RegisterFounderCommand(string FullName, string Email, string Password, string ConfirmPassword) : IRequest<ResultT<Guid>>;
}
