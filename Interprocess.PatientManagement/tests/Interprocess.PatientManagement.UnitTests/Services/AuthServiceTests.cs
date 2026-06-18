using FluentAssertions;
using Interprocess.PatientManagement.Application.DTOs.Auth;
using Interprocess.PatientManagement.Application.Interfaces.Services;
using Interprocess.PatientManagement.Application.Services;
using Interprocess.PatientManagement.Domain.Entities;
using Interprocess.PatientManagement.Domain.Enums;
using Interprocess.PatientManagement.Domain.Interfaces.Repositories;
using Moq;

namespace Interprocess.PatientManagement.UnitTests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _userRepoMock = new Mock<IUserRepository>();
        _jwtServiceMock = new Mock<IJwtService>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _sut = new AuthService(_userRepoMock.Object, _jwtServiceMock.Object, _passwordHasherMock.Object);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ShouldReturnToken()
    {
        var user = new User
        {
            Id = Guid.NewGuid(), Name = "Admin", Email = "admin@test.com",
            PasswordHash = "hash", Status = StatusType.Active,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        var dto = new LoginRequestDto("admin@test.com", "password");
        var expiresAt = DateTime.UtcNow.AddHours(1);

        _userRepoMock.Setup(r => r.GetByEmailAsync(dto.Email, default)).ReturnsAsync(user);
        _passwordHasherMock.Setup(h => h.Verify(dto.Password, user.PasswordHash)).Returns(true);
        _jwtServiceMock.Setup(j => j.GenerateToken(user)).Returns(("token123", expiresAt));

        var result = await _sut.LoginAsync(dto);

        result.Should().NotBeNull();
        result.Token.Should().Be("token123");
        result.Email.Should().Be("admin@test.com");
    }

    [Fact]
    public async Task LoginAsync_WithNonExistentUser_ShouldThrowUnauthorizedAccessException()
    {
        var dto = new LoginRequestDto("unknown@test.com", "password");
        _userRepoMock.Setup(r => r.GetByEmailAsync(dto.Email, default)).ReturnsAsync((User?)null);

        var act = async () => await _sut.LoginAsync(dto);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task LoginAsync_WithWrongPassword_ShouldThrowUnauthorizedAccessException()
    {
        var user = new User
        {
            Id = Guid.NewGuid(), Name = "Admin", Email = "admin@test.com",
            PasswordHash = "hash", Status = StatusType.Active,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        var dto = new LoginRequestDto("admin@test.com", "wrongpassword");

        _userRepoMock.Setup(r => r.GetByEmailAsync(dto.Email, default)).ReturnsAsync(user);
        _passwordHasherMock.Setup(h => h.Verify(dto.Password, user.PasswordHash)).Returns(false);

        var act = async () => await _sut.LoginAsync(dto);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }
}
