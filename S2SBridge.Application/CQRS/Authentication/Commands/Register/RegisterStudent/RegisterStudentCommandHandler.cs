using MediatR;
using Microsoft.Extensions.Logging;
using S2SBridge.Application.Authentication.Enums;
using S2SBridge.Application.Common.Results;
using S2SBridge.Application.Interfaces;
using S2SBridge.Application.Interfaces.Authentication;
using S2SBridge.Domain.Entities.Student;

namespace S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterStudent
{
    public sealed class RegisterStudentCommandHandler: IRequestHandler<RegisterStudentCommand, ResultT<Guid>>
    {
        private readonly IAccountRegistrationService _accountService;
        private readonly IGenericRepository<StudentProfile> _studentRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailVerificationService _emailVerificationService;

        private readonly ILogger<RegisterStudentCommandHandler> _logger;


        public RegisterStudentCommandHandler(IAccountRegistrationService accountService,IGenericRepository<StudentProfile> studentRepository,IUnitOfWork unitOfWork,IEmailVerificationService emailVerificationService,ILogger<RegisterStudentCommandHandler> logger)
        {
            _accountService = accountService;
            _studentRepository = studentRepository;
            _unitOfWork = unitOfWork;
            _emailVerificationService = emailVerificationService;
            _logger = logger;
        }

        public async Task<ResultT<Guid>> Handle(RegisterStudentCommand request,CancellationToken cancellationToken)
        {
            
            var accountResult = await _accountService.RegisterStudentAsync(request,cancellationToken);

            if (!accountResult.IsSuccess)
                return accountResult;

            var userId = accountResult.Value;

            var profile = new StudentProfile
            {
                UserId = userId,
                FullName = request.FullName.Trim(),
                University = request.University.Trim(),
                Major = request.Major.Trim()
            };
            try
            {
                _studentRepository.Add(profile);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                await _accountService.DeleteRegistrationAccountAsync(userId);

                throw;
            }
            catch (Exception)
            {
                var cleanupSucceeded =await _accountService.DeleteRegistrationAccountAsync(userId);

                if (!cleanupSucceeded)
                {
                    return ResultT<Guid>.Failure(new Error("Account.RollbackFailed","Student registration failed and cleanup could not be confirmed.",ErrorType.Failure));
                }

                return ResultT<Guid>.Failure(new Error("Account.ProfileCreationFailed","Failed to create student profile.",ErrorType.Failure));
            }

            try
            {
                var issueResult = await _emailVerificationService.SendVerificationCodeAsync(userId,request.Email.Trim(),cancellationToken);

                if (issueResult != OtpIssueResult.Success)
                {
                    _logger.LogWarning(
                        "Verification OTP was not issued for user {UserId}. Reason: {Reason}",
                        userId,
                        issueResult);
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Failed to send verification email for user {UserId}",userId);
            }

            return ResultT<Guid>.Success(userId);
        }
    }
}
