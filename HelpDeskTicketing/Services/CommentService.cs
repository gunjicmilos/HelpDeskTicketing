using HelpDeskTicketing.Data;
using HelpDeskTicketing.Data.Repositories;
using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskTicketing.Services;

public class CommentService : ICommentService
{
    private readonly ApplicationDbContext _context;
    private readonly IRepository<Comment> _commentRepository;
    private readonly IRepository<Ticket> _ticketRepository;
    private readonly ILogger<CommentService> _logger;
    
    public CommentService(
        ApplicationDbContext context,
        IRepository<Comment> commentRepository,
        IRepository<Ticket> ticketRepository,
        ILogger<CommentService> logger)
    {
        _context = context;
        _commentRepository = commentRepository;
        _ticketRepository = ticketRepository;
        _logger = logger;
    }
    
    public async Task<IEnumerable<Comment>> GetCommentsByTicketIdAsync(int ticketId)
    {
        return await _context.Comments
            .Include(c => c.User)
            .Where(c => c.TicketId == ticketId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<Comment?> GetCommentByIdAsync(int id)
    {
        return await _context.Comments
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
    
    public async Task<Comment> CreateCommentAsync(CreateCommentDto commentDto, string userId)
    {
        var ticket = await _ticketRepository.GetByIdAsync(commentDto.TicketId);
        if (ticket == null)
        {
            throw new InvalidOperationException("Ticket not found");
        }
        
        var comment = new Comment
        {
            Text = commentDto.Text,
            CreatedAt = DateTime.UtcNow,
            TicketId = commentDto.TicketId,
            UserId = userId
        };
        
        var createdComment = await _commentRepository.AddAsync(comment);
        _logger.LogInformation("Comment created for ticket {TicketId} by user {UserId}", commentDto.TicketId, userId);
        
        return await _context.Comments
            .Include(c => c.User)
            .FirstAsync(c => c.Id == createdComment.Id);
    }
    
    public async Task<Comment?> UpdateCommentAsync(int id, UpdateCommentDto commentDto, string userId)
    {
        var comment = await _context.Comments
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == id);
            
        if (comment == null)
            return null;
            
        if (comment.UserId != userId)
        {
            throw new UnauthorizedAccessException("You can only update your own comments");
        }
        
        comment.Text = commentDto.Text;
        
        await _context.SaveChangesAsync();
        _logger.LogInformation("Comment {CommentId} updated by user {UserId}", id, userId);
        
        return comment;
    }
    
    public async Task<bool> DeleteCommentAsync(int id, string userId)
    {
        var comment = await _commentRepository.GetByIdAsync(id);
        if (comment == null)
            return false;
            
        if (comment.UserId != userId)
        {
            throw new UnauthorizedAccessException("You can only delete your own comments");
        }
        
        await _commentRepository.DeleteAsync(comment);
        _logger.LogInformation("Comment {CommentId} deleted by user {UserId}", id, userId);
        
        return true;
    }
}
