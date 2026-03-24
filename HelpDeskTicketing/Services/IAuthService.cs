using HelpDeskTicketing.Models.DTOs;

namespace HelpDeskTicketing.Services;

public interface IAuthService
{
    Task<(bool Success, string? ErrorMessage, AuthResponseDto? Data)> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
    Task<bool> CreateRolesAsync();
}
