using MediatR;
using S2SBridge.Application.Common.Results;

namespace S2SBridge.Application.CQRS.AuthenticationCQRS.Commands.Logout;

public sealed record LogoutCommand(string RefreshToken) : IRequest<Result>;
