using Interprocess.PatientManagement.Domain.Entities;

namespace Interprocess.PatientManagement.Application.Interfaces.Services;

public interface IJwtService
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}
