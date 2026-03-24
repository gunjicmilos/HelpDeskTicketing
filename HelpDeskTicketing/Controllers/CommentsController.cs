using System.Security.Claims;
using AutoMapper;
using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskTicketing.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;
    private readonly IMapper _mapper;
    
    public CommentsController(
        ICommentService commentService,
        IMapper mapper)
    {
        _commentService = commentService;
        _mapper = mapper;
    }
    
    /// <summary>
    /// Get all comments for a ticket
    /// </summary>
    [HttpGet("ticket/{ticketId}")]
    public async Task<IActionResult> GetCommentsByTicketId(int ticketId)
    {
        var comments = await _commentService.GetCommentsByTicketIdAsync(ticketId);
        var commentDtos = _mapper.Map<IEnumerable<CommentDto>>(comments);
        
        return Ok(commentDtos);
    }
    
    /// <summary>
    /// Add comment to a ticket
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AddComment([FromBody] CreateCommentDto createCommentDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
            
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        try
        {
            var comment = await _commentService.CreateCommentAsync(createCommentDto, userId!);
            var commentDto = _mapper.Map<CommentDto>(comment);
            
            return CreatedAtAction(nameof(GetCommentsByTicketId), 
                new { ticketId = createCommentDto.TicketId }, 
                commentDto);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
    
    /// <summary>
    /// Update comment (comment owner only)
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateComment(int id, [FromBody] UpdateCommentDto updateCommentDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
            
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        try
        {
            var comment = await _commentService.UpdateCommentAsync(id, updateCommentDto, userId!);
            
            if (comment == null)
                return NotFound(new { message = "Comment not found" });
                
            var commentDto = _mapper.Map<CommentDto>(comment);
            return Ok(commentDto);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
    
    /// <summary>
    /// Delete comment (Admin only or comment owner)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        try
        {
            var result = await _commentService.DeleteCommentAsync(id, userId!);
            
            if (!result)
                return NotFound(new { message = "Comment not found" });
                
            return NoContent();
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
    }
}
