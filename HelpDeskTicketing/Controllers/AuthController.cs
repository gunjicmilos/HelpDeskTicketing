using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Services;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskTicketing.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;
    
    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }
    
    /// <summary>
    /// Register a new user
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
            
        var (success, errorMessage, data) = await _authService.RegisterAsync(registerDto);
        
        if (!success)
        {
            _logger.LogWarning("Registration failed for email: {Email}. Error: {Error}", registerDto.Email, errorMessage);
            return BadRequest(new { message = errorMessage });
        }
        
        _logger.LogInformation("User registered successfully: {Email}", registerDto.Email);
        return Ok(data);
    }
    
    /// <summary>
    /// Login user
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
            
        var result = await _authService.LoginAsync(loginDto);
        
        if (result == null)
        {
            _logger.LogWarning("Login failed for email: {Email}", loginDto.Email);
            return Unauthorized(new { message = "Invalid email or password" });
        }
        
        _logger.LogInformation("User logged in successfully: {Email}", loginDto.Email);
        return Ok(result);
    }
}
