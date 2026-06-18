using Interprocess.PatientManagement.Application.DTOs.Auth;

namespace Interprocess.PatientManagement.Application.Interfaces.Services;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken = default);
}
