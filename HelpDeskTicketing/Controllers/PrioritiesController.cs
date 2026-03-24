using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskTicketing.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PrioritiesController : ControllerBase
{
    private readonly IPriorityService _priorityService;
    private readonly ILogger<PrioritiesController> _logger;
    
    public PrioritiesController(
        IPriorityService priorityService,
        ILogger<PrioritiesController> logger)
    {
        _priorityService = priorityService;
        _logger = logger;
    }
    
    /// <summary>
    /// Get all priorities (cached) - Available to all authenticated users
    /// </summary>
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllPriorities()
    {
        var priorities = await _priorityService.GetAllPrioritiesAsync();
        return Ok(priorities);
    }
    
    /// <summary>
    /// Get priority by ID - Available to all authenticated users
    /// </summary>
    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetPriorityById(int id)
    {
        var priority = await _priorityService.GetPriorityByIdAsync(id);
        
        if (priority == null)
            return NotFound(new { message = "Priority not found" });
            
        return Ok(priority);
    }
    
    /// <summary>
    /// Create new priority (Admin only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreatePriority([FromBody] CreatePriorityDto createPriorityDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
            
        var createdPriority = await _priorityService.CreatePriorityAsync(createPriorityDto);
        
        return CreatedAtAction(nameof(GetPriorityById), new { id = createdPriority.Id }, createdPriority);
    }
    
    /// <summary>
    /// Update priority (Admin only)
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdatePriority(int id, [FromBody] UpdatePriorityDto updatePriorityDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
            
        var updatedPriority = await _priorityService.UpdatePriorityAsync(id, updatePriorityDto);
        
        if (updatedPriority == null)
            return NotFound(new { message = "Priority not found" });
            
        return Ok(updatedPriority);
    }
    
    /// <summary>
    /// Delete priority (Admin only)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeletePriority(int id)
    {
        var result = await _priorityService.DeletePriorityAsync(id);
        
        if (!result)
            return NotFound(new { message = "Priority not found" });
            
        return NoContent();
    }
}

