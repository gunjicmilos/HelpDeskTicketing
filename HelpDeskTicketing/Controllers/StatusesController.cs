using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskTicketing.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StatusesController : ControllerBase
{
    private readonly IStatusService _statusService;
    private readonly ILogger<StatusesController> _logger;
    
    public StatusesController(
        IStatusService statusService,
        ILogger<StatusesController> _logger)
    {
        _statusService = statusService;
        this._logger = _logger;
    }
    
    /// <summary>
    /// Get all statuses (cached) - Available to all authenticated users
    /// </summary>
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllStatuses()
    {
        var statuses = await _statusService.GetAllStatusesAsync();
        return Ok(statuses);
    }
    
    /// <summary>
    /// Get status by ID - Available to all authenticated users
    /// </summary>
    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetStatusById(int id)
    {
        var status = await _statusService.GetStatusByIdAsync(id);
        
        if (status == null)
            return NotFound(new { message = "Status not found" });
            
        return Ok(status);
    }
    
    /// <summary>
    /// Create new status (Admin only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateStatus([FromBody] CreateStatusDto createStatusDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
            
        var createdStatus = await _statusService.CreateStatusAsync(createStatusDto);
        
        return CreatedAtAction(nameof(GetStatusById), new { id = createdStatus.Id }, createdStatus);
    }
    
    /// <summary>
    /// Update status (Admin only)
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto updateStatusDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
            
        var updatedStatus = await _statusService.UpdateStatusAsync(id, updateStatusDto);
        
        if (updatedStatus == null)
            return NotFound(new { message = "Status not found" });
            
        return Ok(updatedStatus);
    }
    
    /// <summary>
    /// Delete status (Admin only)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteStatus(int id)
    {
        var result = await _statusService.DeleteStatusAsync(id);
        
        if (!result)
            return NotFound(new { message = "Status not found" });
            
        return NoContent();
    }
}

