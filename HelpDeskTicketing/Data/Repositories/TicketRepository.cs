using HelpDeskTicketing.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskTicketing.Data.Repositories;

public class TicketRepository : Repository<Ticket>, ITicketRepository
{
    public TicketRepository(ApplicationDbContext context) : base(context)
    {
    }
    
    public async Task<IEnumerable<Ticket>> GetTicketsWithDetailsAsync()
    {
        return await _context.Tickets
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Category)
            .Include(t => t.Customer)
            .Include(t => t.AssignedAgent)
            .Include(t => t.Comments)
            .ToListAsync();
    }
    
    public async Task<Ticket?> GetTicketByIdWithDetailsAsync(int id)
    {
        return await _context.Tickets
            .AsNoTracking()
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Category)
            .Include(t => t.Customer)
            .Include(t => t.AssignedAgent)
            .Include(t => t.Comments)
                .ThenInclude(c => c.User)
            .FirstOrDefaultAsync(t => t.Id == id);
    }
    
    public async Task<IEnumerable<Ticket>> GetTicketsByCustomerIdAsync(string customerId)
    {
        return await _context.Tickets
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Category)
            .Include(t => t.AssignedAgent)
            .Where(t => t.CustomerId == customerId)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Ticket>> GetTicketsByAgentIdAsync(string agentId)
    {
        return await _context.Tickets
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Category)
            .Include(t => t.Customer)
            .Where(t => t.AssignedAgentId == agentId)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Ticket>> GetTicketsWithDetailsPaginatedAsync(int pageNumber, int pageSize)
    {
        return await _context.Tickets
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Category)
            .Include(t => t.Customer)
            .Include(t => t.AssignedAgent)
            .OrderByDescending(t => t.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}
