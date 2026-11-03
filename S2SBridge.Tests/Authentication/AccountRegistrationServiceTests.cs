using Microsoft.AspNetCore.Identity;
using Moq;
using S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterFounder;
using S2SBridge.Infrastructure.AuthenticationServices.Services;
using S2SBridge.Infrastructure.Identity;
using S2SBridge.Infrastructure.Identity.Constants;

namespace S2SBridge.Tests.Authentication
{
    public class AccountRegistrationServiceTests
    {
        [Fact]
        public async Task RegisterFounder_WhenRoleAssignmentFails_ShouldDeleteUser()
        {
            // Arrange
            var userStore = new Mock<IUserStore<ApplicationUser>>();

            var userManager = new Mock<UserManager<ApplicationUser>>(
                userStore.Object,
                null!, null!, null!, null!,
                null!, null!, null!, null!
            );

            userManager
                .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            userManager
                .Setup(x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);

            userManager
                .Setup(x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    IdentityRoles.Founder))
                .ReturnsAsync(IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "RoleAssignmentFailed",
                        Description = "Role assignment failed."
                    }));

            userManager
                .Setup(x => x.DeleteAsync(
                    It.IsAny<ApplicationUser>()))
                .ReturnsAsync(IdentityResult.Success);

            var service = new AccountRegistrationService(
                userManager.Object
            );

            var command = new RegisterFounderCommand(
                "Test Founder",
                "founder@example.com",
                "Test@12345",
                "Test@12345"
            );

            // Act
            var result = await service.RegisterFounderAsync(command);

            // Assert
            Assert.False(result.IsSuccess);

            userManager.Verify(
                x => x.DeleteAsync(It.IsAny<ApplicationUser>()),
                Times.Once
            );
        }
    
        [Fact]
        public async Task RegisterFounder_WhenUserCreationFails_ShouldNotAssignRole()
        {
            // Arrange
            var userStore = new Mock<IUserStore<ApplicationUser>>();

            var userManager = new Mock<UserManager<ApplicationUser>>(
                userStore.Object,
                null!, null!, null!, null!,
                null!, null!, null!, null!
            );

            userManager
                .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            userManager
                .Setup(x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "PasswordTooShort",
                        Description = "Password is too short."
                    }));

            var service = new AccountRegistrationService(
                userManager.Object
            );

            var command = new RegisterFounderCommand(
                "Test Founder",
                "founder@example.com",
                "123",
                "123"
            );

            // Act
            var result = await service.RegisterFounderAsync(command);

            // Assert
            Assert.False(result.IsSuccess);

            userManager.Verify(
                x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>()),
                Times.Never
            );

            userManager.Verify(
                x => x.DeleteAsync(It.IsAny<ApplicationUser>()),
                Times.Never
            );
        }
        [Fact]
        public async Task RegisterFounder_WhenCleanupFails_ShouldReturnFailure()
        {
            // Arrange
            var userStore = new Mock<IUserStore<ApplicationUser>>();

            var userManager = new Mock<UserManager<ApplicationUser>>(
                userStore.Object,
                null!, null!, null!, null!,
                null!, null!, null!, null!
            );

            userManager
                .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            userManager
                .Setup(x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);

            userManager
                .Setup(x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    IdentityRoles.Founder))
                .ReturnsAsync(IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "RoleAssignmentFailed",
                        Description = "Role assignment failed."
                    }));

            userManager
                .Setup(x => x.DeleteAsync(
                    It.IsAny<ApplicationUser>()))
                .ReturnsAsync(IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "DeleteFailed",
                        Description = "Failed to delete user."
                    }));

            var service = new AccountRegistrationService(
                userManager.Object
            );

            var command = new RegisterFounderCommand(
                "Test Founder",
                "founder@example.com",
                "Test@12345",
                "Test@12345"
            );

            // Act
            var result = await service.RegisterFounderAsync(command);

            // Assert
            Assert.False(result.IsSuccess);

            Assert.Contains(
                result.Error,
                error => error.Code == "Account.RollbackFailed"
            );

            userManager.Verify(
                x => x.DeleteAsync(It.IsAny<ApplicationUser>()),
                Times.Once
            );
        }
        [Fact]
        public async Task RegisterFounder_WhenAllStepsSucceed_ShouldReturnUserId()
        {
            // Arrange
            var userStore = new Mock<IUserStore<ApplicationUser>>();

            var userManager = new Mock<UserManager<ApplicationUser>>(
                userStore.Object,
                null!, null!, null!, null!,
                null!, null!, null!, null!
            );

            userManager
                .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            userManager
                .Setup(x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>()))
                .Callback<ApplicationUser, string>((user, password) =>
                {
                    user.Id = Guid.NewGuid();
                })
                .ReturnsAsync(IdentityResult.Success);

            userManager
                .Setup(x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    IdentityRoles.Founder))
                .ReturnsAsync(IdentityResult.Success);

            var service = new AccountRegistrationService(
                userManager.Object
            );

            var command = new RegisterFounderCommand(
                "Test Founder",
                "founder@example.com",
                "Test@12345",
                "Test@12345"
            );

            // Act
            var result = await service.RegisterFounderAsync(command);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotEqual(Guid.Empty, result.Value);

            userManager.Verify(
                x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    IdentityRoles.Founder),
                Times.Once
            );

            userManager.Verify(
                x => x.DeleteAsync(It.IsAny<ApplicationUser>()),
                Times.Never
            );
        }
        [Fact]
        public async Task RegisterFounder_WhenRoleAssignmentThrows_ShouldDeleteUser()
        {
            // Arrange
            var userStore = new Mock<IUserStore<ApplicationUser>>();

            var userManager = new Mock<UserManager<ApplicationUser>>(
                userStore.Object,
                null!, null!, null!, null!,
                null!, null!, null!, null!
            );

            userManager
                .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            userManager
                .Setup(x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);

            userManager
                .Setup(x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    IdentityRoles.Founder))
                .ThrowsAsync(new InvalidOperationException(
                    "Simulated role assignment failure."
                ));

            userManager
                .Setup(x => x.DeleteAsync(
                    It.IsAny<ApplicationUser>()))
                .ReturnsAsync(IdentityResult.Success);

            var service = new AccountRegistrationService(
                userManager.Object
            );

            var command = new RegisterFounderCommand(
                "Test Founder",
                "founder.exception@example.com",
                "Test@12345",
                "Test@12345"
            );

            // Act
            var result = await service.RegisterFounderAsync(command);

            // Assert
            Assert.False(result.IsSuccess);

            Assert.Contains(
                result.Error,
                error => error.Code == "Account.RoleAssignmentFailed"
            );

            userManager.Verify(
                x => x.DeleteAsync(It.IsAny<ApplicationUser>()),
                Times.Once
            );
        }
    }
}
