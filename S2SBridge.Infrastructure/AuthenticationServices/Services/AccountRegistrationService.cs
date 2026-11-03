using Microsoft.AspNetCore.Identity;
using S2SBridge.Application.Common.Results;
using S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterFounder;
using S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterStudent;
using S2SBridge.Application.Interfaces.Authentication;
using S2SBridge.Infrastructure.Identity;
using S2SBridge.Infrastructure.Identity.Constants;

namespace S2SBridge.Infrastructure.AuthenticationServices.Services
{
    public class AccountRegistrationService : IAccountRegistrationService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountRegistrationService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public Task<ResultT<Guid>> RegisterFounderAsync(RegisterFounderCommand command, CancellationToken cancellationToken = default)
        {
            return CreateAccountAsync(command.FullName,command.Email,command.Password,IdentityRoles.Founder,cancellationToken);
        }

        public Task<ResultT<Guid>> RegisterStudentAsync(RegisterStudentCommand command, CancellationToken cancellationToken = default)
        {
            return CreateAccountAsync(command.FullName,command.Email,command.Password,IdentityRoles.Student,cancellationToken);
        }
        private async Task<ResultT<Guid>> CreateAccountAsync(string fullName,string email,string password,string role,CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            email = email.Trim();

            var existingUser =await _userManager.FindByEmailAsync(email);

            if (existingUser is not null)
            {
                return ResultT<Guid>.Failure(new Error("Account.EmailAlreadyExists","An account with this email already exists.", ErrorType.Conflict));
            }

            var user = new ApplicationUser
            {
                FullName = fullName.Trim(),
                Email = email,
                UserName = email,
                EmailConfirmed = false
            };

            var createResult = await _userManager.CreateAsync(user,password);

            if (!createResult.Succeeded)
            {
                return ResultT<Guid>.Failures(createResult.Errors.Select(error =>new Error(error.Code,error.Description,ErrorType.Validation)));
            }
            IdentityResult roleResult;
            try
            {
                roleResult = await _userManager.AddToRoleAsync(user,role);
            }
            catch (OperationCanceledException)
            {
                await TryDeleteUserAsync(user);
                throw;
            }
            catch (Exception)
            {
                return await HandleRegistrationFailureAsync(user);
            }

            if (!roleResult.Succeeded)
                return await HandleRegistrationFailureAsync(user);

            return ResultT<Guid>.Success(user.Id);
        }

        private async Task<ResultT<Guid>> HandleRegistrationFailureAsync(ApplicationUser user)
        {
            var cleanupSucceeded = await TryDeleteUserAsync(user);

            if (!cleanupSucceeded)
            {
                return ResultT<Guid>.Failure(new Error("Account.RollbackFailed","Registration failed and account cleanup failed.",ErrorType.Failure));
            }

            return ResultT<Guid>.Failure(new Error("Account.RoleAssignmentFailed","Failed to assign the account role.",ErrorType.Failure));
        }
        private async Task<bool> TryDeleteUserAsync(ApplicationUser user)
        {
            try
            {
                var deleteResult =await _userManager.DeleteAsync(user);
                return deleteResult.Succeeded;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> DeleteRegistrationAccountAsync(Guid userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user is null)
                    return false;
                return await TryDeleteUserAsync(user);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}

