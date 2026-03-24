using HelpDeskTicketing.Models.DTOs;

namespace HelpDeskTicketing.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllAgentsAsync();
    Task<IEnumerable<UserDto>> GetAllCustomersAsync();
    Task<UserDto> CreateUserAsync(CreateUserDto createUserDto);
}
