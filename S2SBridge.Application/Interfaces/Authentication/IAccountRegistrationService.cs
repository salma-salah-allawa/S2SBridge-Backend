using S2SBridge.Application.Common.Results;
using S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterFounder;
using S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterStudent;

namespace S2SBridge.Application.Interfaces.Authentication
{
    public interface IAccountRegistrationService
    {
        Task<ResultT<Guid>> RegisterFounderAsync(RegisterFounderCommand command,CancellationToken cancellationToken = default);
        Task<ResultT<Guid>> RegisterStudentAsync(RegisterStudentCommand command,CancellationToken cancellationToken = default);
        Task<bool> DeleteRegistrationAccountAsync(Guid userId);
    }
}
