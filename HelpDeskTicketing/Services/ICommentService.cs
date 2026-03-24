using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Models.Entities;

namespace HelpDeskTicketing.Services;

public interface ICommentService
{
    Task<IEnumerable<Comment>> GetCommentsByTicketIdAsync(int ticketId);
    Task<Comment?> GetCommentByIdAsync(int id);
    Task<Comment> CreateCommentAsync(CreateCommentDto commentDto, string userId);
    Task<Comment?> UpdateCommentAsync(int id, UpdateCommentDto commentDto, string userId);
    Task<bool> DeleteCommentAsync(int id, string userId);
}
