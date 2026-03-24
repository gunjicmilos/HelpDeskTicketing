using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskTicketing.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<UserService> _logger;
    
    public UserService(UserManager<ApplicationUser> userManager, ILogger<UserService> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }
    
    public async Task<IEnumerable<UserDto>> GetAllAgentsAsync()
    {
        var usersInAgentRole = await _userManager.GetUsersInRoleAsync("Agent");
        var usersInAdminRole = await _userManager.GetUsersInRoleAsync("Admin");
        
        var allAgents = usersInAgentRole.Concat(usersInAdminRole).Distinct();
        
        return allAgents.Select(user => new UserDto
        {
            Id = user.Id,
            Email = user.Email!,
            FullName = user.FullName
        });
    }
    
    public async Task<IEnumerable<UserDto>> GetAllCustomersAsync()
    {
        var usersInCustomerRole = await _userManager.GetUsersInRoleAsync("Customer");
        
        return usersInCustomerRole.Select(user => new UserDto
        {
            Id = user.Id,
            Email = user.Email!,
            FullName = user.FullName
        });
    }
    
    public async Task<UserDto> CreateUserAsync(CreateUserDto createUserDto)
    {
        // Check if user with this email already exists
        var existingUser = await _userManager.FindByEmailAsync(createUserDto.Email);
        if (existingUser != null)
        {
            throw new InvalidOperationException($"User with email {createUserDto.Email} already exists");
        }
        
        // Validate role
        if (createUserDto.Role != "Agent" && createUserDto.Role != "Admin")
        {
            throw new InvalidOperationException("Role must be either 'Agent' or 'Admin'");
        }
        
        // Create new user
        var user = new ApplicationUser
        {
            UserName = createUserDto.Email,
            Email = createUserDto.Email,
            FullName = createUserDto.FullName,
            EmailConfirmed = true
        };
        
        var result = await _userManager.CreateAsync(user, createUserDto.Password);
        
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to create user: {errors}");
        }
        
        // Assign role
        var roleResult = await _userManager.AddToRoleAsync(user, createUserDto.Role);
        
        if (!roleResult.Succeeded)
        {
            // If role assignment fails, delete the user
            await _userManager.DeleteAsync(user);
            var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to assign role: {errors}");
        }
        
        _logger.LogInformation("User created: {Email} with role {Role}", user.Email, createUserDto.Role);
        
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName
        };
    }
}
