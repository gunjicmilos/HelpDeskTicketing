using HelpDeskTicketing.Models.DTOs;

namespace HelpDeskTicketing.Services;

public interface ITicketService
{
    Task<PagedResult<TicketDto>> GetAllTicketsAsync(int pageNumber, int pageSize);
    Task<TicketDetailDto?> GetTicketByIdAsync(int id);
    Task<TicketDto> CreateTicketAsync(CreateTicketDto createTicketDto, string customerId);
    Task<TicketDto?> UpdateTicketAsync(int id, UpdateTicketDto updateTicketDto);
    Task<bool> DeleteTicketAsync(int id);
    Task<IEnumerable<TicketDto>> GetTicketsByCustomerIdAsync(string customerId);
    Task<IEnumerable<TicketDto>> GetTicketsByAgentIdAsync(string agentId);
}
