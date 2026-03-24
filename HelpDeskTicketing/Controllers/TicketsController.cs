using System.Security.Claims;
using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskTicketing.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly ILogger<TicketsController> _logger;
    
    public TicketsController(ITicketService ticketService, ILogger<TicketsController> logger)
    {
        _ticketService = ticketService;
        _logger = logger;
    }
    
    /// <summary>
    /// Get all tickets with pagination (all authenticated users can see all tickets)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAllTickets([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            return BadRequest(new { message = "Invalid pagination parameters" });
            
        var result = await _ticketService.GetAllTicketsAsync(pageNumber, pageSize);
        return Ok(result);
    }
    
    /// <summary>
    /// Get ticket by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTicketById(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userRole = User.FindFirstValue(ClaimTypes.Role);
        
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        
        if (ticket == null)
            return NotFound(new { message = "Ticket not found" });
            
        // Check authorization: Admin/Agent can see all, Customer can only see their own
        if (userRole == "Customer")
        {
            var customerTickets = await _ticketService.GetTicketsByCustomerIdAsync(userId!);
            if (!customerTickets.Any(t => t.Id == id))
                return Forbid();
        }
        
        return Ok(ticket);
    }
    
    /// <summary>
    /// Create new ticket (Customer and Admin)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Customer,Agent,Admin")]
    public async Task<IActionResult> CreateTicket([FromBody] CreateTicketDto createTicketDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
            
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        try
        {
            var ticket = await _ticketService.CreateTicketAsync(createTicketDto, userId!);
            
            _logger.LogInformation("Ticket created: {TicketId} by user {UserId}", ticket.Id, userId);
            
            return CreatedAtAction(nameof(GetTicketById), new { id = ticket.Id }, ticket);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    /// <summary>
    /// Update ticket
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTicket(int id, [FromBody] UpdateTicketDto updateTicketDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
            
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userRole = User.FindFirstValue(ClaimTypes.Role);
        
        // Check authorization
        if (userRole == "Customer")
        {
            var customerTickets = await _ticketService.GetTicketsByCustomerIdAsync(userId!);
            if (!customerTickets.Any(t => t.Id == id))
                return Forbid();
                
            // Customers can only update title and description
            updateTicketDto.StatusId = null;
            updateTicketDto.AssignedAgentId = null;
        }
        
        try
        {
            var ticket = await _ticketService.UpdateTicketAsync(id, updateTicketDto);
            
            if (ticket == null)
                return NotFound(new { message = "Ticket not found" });
                
            _logger.LogInformation("Ticket updated: {TicketId} by user {UserId}", id, userId);
            
            return Ok(ticket);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    /// <summary>
    /// Delete ticket (Admin only)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteTicket(int id)
    {
        var result = await _ticketService.DeleteTicketAsync(id);
        
        if (!result)
            return NotFound(new { message = "Ticket not found" });
            
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        _logger.LogInformation("Ticket deleted: {TicketId} by user {UserId}", id, userId);
        
        return NoContent();
    }
    
    /// <summary>
    /// Get tickets for current customer
    /// </summary>
    [HttpGet("my-tickets")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyTickets()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var tickets = await _ticketService.GetTicketsByCustomerIdAsync(userId!);
        
        return Ok(tickets);
    }
    
    /// <summary>
    /// Get tickets assigned to current agent
    /// </summary>
    [HttpGet("assigned-to-me")]
    [Authorize(Roles = "Agent,Admin")]
    public async Task<IActionResult> GetMyAssignedTickets()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var tickets = await _ticketService.GetTicketsByAgentIdAsync(userId!);
        
        return Ok(tickets);
    }
}
