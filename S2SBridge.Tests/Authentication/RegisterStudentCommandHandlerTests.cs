using Microsoft.Extensions.Logging;
using Moq;
using S2SBridge.Application.Common.Results;
using S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterStudent;
using S2SBridge.Application.Interfaces;
using S2SBridge.Application.Interfaces.Authentication;
using S2SBridge.Domain.Entities.Student;

namespace S2SBridge.Tests.Authentication;

public class RegisterStudentCommandHandlerTests
{
    private readonly Mock<IAccountRegistrationService> _accountService;
    private readonly Mock<IGenericRepository<StudentProfile>> _repository;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IEmailVerificationService> _emailVerificationService;
    private readonly Mock<ILogger<RegisterStudentCommandHandler>> _logger;

    private readonly RegisterStudentCommandHandler _handler;

    public RegisterStudentCommandHandlerTests()
    {
        _accountService = new Mock<IAccountRegistrationService>();
        _repository = new Mock<IGenericRepository<StudentProfile>>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _emailVerificationService = new Mock<IEmailVerificationService>();
        _logger = new Mock<ILogger<RegisterStudentCommandHandler>>();


        _handler = new RegisterStudentCommandHandler(
            _accountService.Object,
            _repository.Object,
            _unitOfWork.Object,
            _emailVerificationService.Object,
            _logger.Object
        );
    }

    private static RegisterStudentCommand CreateCommand()
    {
        return new RegisterStudentCommand(
            "Test Student",
            "student@example.com",
            "Test@12345",
            "Test@12345",
            "Cairo University",
            "Computer Science"
        );
    }

    // Test 1: Identity Registration Failed
    [Fact]
    public async Task WhenAccountCreationFails_ShouldNotCreateProfile()
    {
        // Arrange
        _accountService
            .Setup(x => x.RegisterStudentAsync(
                It.IsAny<RegisterStudentCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ResultT<Guid>.Failure(
                new Error(
                    "Account.CreationFailed",
                    "Account creation failed.",
                    ErrorType.Failure
                )
            ));

        // Act
        var result = await _handler.Handle(
            CreateCommand(),
            CancellationToken.None
        );

        // Assert
        Assert.False(result.IsSuccess);

        _repository.Verify(
            x => x.Add(It.IsAny<StudentProfile>()),
            Times.Never
        );

        _unitOfWork.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    // Test 2: Profile Save Failed
    [Fact]
    public async Task WhenProfileSaveFails_ShouldCleanupAccount()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _accountService
            .Setup(x => x.RegisterStudentAsync(
                It.IsAny<RegisterStudentCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ResultT<Guid>.Success(userId));

        _unitOfWork
            .Setup(x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        _accountService
            .Setup(x => x.DeleteRegistrationAccountAsync(userId))
            .ReturnsAsync(true);

        // Act
        var result = await _handler.Handle(
            CreateCommand(),
            CancellationToken.None
        );

        // Assert
        Assert.False(result.IsSuccess);

        _accountService.Verify(
            x => x.DeleteRegistrationAccountAsync(userId),
            Times.Once
        );

        Assert.Contains(
            result.Error,
            e => e.Code == "Account.ProfileCreationFailed"
        );
    }

    // Test 3: Cleanup Failed
    [Fact]
    public async Task WhenCleanupFails_ShouldReturnRollbackFailed()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _accountService
            .Setup(x => x.RegisterStudentAsync(
                It.IsAny<RegisterStudentCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ResultT<Guid>.Success(userId));

        _unitOfWork
            .Setup(x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        _accountService
            .Setup(x => x.DeleteRegistrationAccountAsync(userId))
            .ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(
            CreateCommand(),
            CancellationToken.None
        );

        // Assert
        Assert.False(result.IsSuccess);

        Assert.Contains(
            result.Error,
            e => e.Code == "Account.RollbackFailed"
        );
    }

    // Test 4: Successful Registration
    [Fact]
    public async Task WhenAllStepsSucceed_ShouldReturnUserId()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _accountService
            .Setup(x => x.RegisterStudentAsync(
                It.IsAny<RegisterStudentCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ResultT<Guid>.Success(userId));

        _unitOfWork
            .Setup(x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(
            CreateCommand(),
            CancellationToken.None
        );

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(userId, result.Value);

        _repository.Verify(
            x => x.Add(It.Is<StudentProfile>(
                p => p.UserId == userId &&
                     p.FullName == "Test Student" &&
                     p.University == "Cairo University" &&
                     p.Major == "Computer Science"
            )),
            Times.Once
        );

        _unitOfWork.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once
        );

        _accountService.Verify(
            x => x.DeleteRegistrationAccountAsync(
                It.IsAny<Guid>()),
            Times.Never
        );
    }
}
