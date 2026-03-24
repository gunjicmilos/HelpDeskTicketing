using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskTicketing.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;
    
    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }
    
    /// <summary>
    /// Get all agents and admins (users who can be assigned to tickets)
    /// </summary>
    [HttpGet("agents")]
    public async Task<IActionResult> GetAllAgents()
    {
        var agents = await _userService.GetAllAgentsAsync();
        return Ok(agents);
    }
    
    /// <summary>
    /// Get all customers
    /// </summary>
    [HttpGet("customers")]
    [Authorize(Roles = "Admin,Agent")]
    public async Task<IActionResult> GetAllCustomers()
    {
        var customers = await _userService.GetAllCustomersAsync();
        return Ok(customers);
    }
    
    /// <summary>
    /// Create new Agent or Admin user (Admin only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto createUserDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        try
        {
            var user = await _userService.CreateUserAsync(createUserDto);
            
            _logger.LogInformation("User created: {Email} with role {Role}", createUserDto.Email, createUserDto.Role);
            
            return CreatedAtAction(nameof(GetAllAgents), null, user);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
