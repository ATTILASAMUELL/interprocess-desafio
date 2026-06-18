namespace Interprocess.PatientManagement.Application.DTOs.Auth;

public record LoginResponseDto(string Token, DateTime ExpiresAt, string Name, string Email);
