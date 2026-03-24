using HelpDeskTicketing.Models.Entities;

namespace HelpDeskTicketing.Data.Repositories;

public interface ITicketRepository : IRepository<Ticket>
{
    Task<IEnumerable<Ticket>> GetTicketsWithDetailsAsync();
    Task<Ticket?> GetTicketByIdWithDetailsAsync(int id);
    Task<IEnumerable<Ticket>> GetTicketsByCustomerIdAsync(string customerId);
    Task<IEnumerable<Ticket>> GetTicketsByAgentIdAsync(string agentId);
    Task<IEnumerable<Ticket>> GetTicketsWithDetailsPaginatedAsync(int pageNumber, int pageSize);
}
