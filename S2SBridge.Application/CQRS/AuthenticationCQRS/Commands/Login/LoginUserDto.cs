namespace S2SBridge.Application.CQRS.AuthenticationCQRS.Commands.Login
{
    public sealed record LoginUserDto(
        Guid Id,
        string FullName,
        string Email,
        string Role
    );
}