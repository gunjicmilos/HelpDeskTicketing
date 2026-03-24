using AutoMapper;
using HelpDeskTicketing.Data;
using HelpDeskTicketing.Data.Repositories;
using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskTicketing.Services;

public class TicketService : ITicketService
{
    private readonly ApplicationDbContext _context;
    private readonly ITicketRepository _ticketRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<TicketService> _logger;
    
    public TicketService(
        ApplicationDbContext context,
        ITicketRepository ticketRepository,
        IMapper mapper,
        ILogger<TicketService> logger)
    {
        _context = context;
        _ticketRepository = ticketRepository;
        _mapper = mapper;
        _logger = logger;
    }
    
    public async Task<PagedResult<TicketDto>> GetAllTicketsAsync(int pageNumber, int pageSize)
    {
        _logger.LogInformation("Getting tickets page {PageNumber} with size {PageSize}", pageNumber, pageSize);
        
        var tickets = await _ticketRepository.GetTicketsWithDetailsPaginatedAsync(pageNumber, pageSize);
        var totalCount = await _ticketRepository.CountAsync();
        
        var ticketDtos = _mapper.Map<IEnumerable<TicketDto>>(tickets);
        
        var result = new PagedResult<TicketDto>
        {
            Items = ticketDtos,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        
        return result;
    }
    
    public async Task<TicketDetailDto?> GetTicketByIdAsync(int id)
    {
        var ticket = await _ticketRepository.GetTicketByIdWithDetailsAsync(id);
        if (ticket == null)
            return null;
            
        return _mapper.Map<TicketDetailDto>(ticket);
    }
    
    public async Task<TicketDto> CreateTicketAsync(CreateTicketDto createTicketDto, string customerId)
    {
        // Validate that Category exists
        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == createTicketDto.CategoryId);
        if (!categoryExists)
        {
            throw new InvalidOperationException($"Category with id {createTicketDto.CategoryId} does not exist");
        }
        
        // Validate that Priority exists
        var priorityExists = await _context.Priorities.AnyAsync(p => p.Id == createTicketDto.PriorityId);
        if (!priorityExists)
        {
            throw new InvalidOperationException($"Priority with id {createTicketDto.PriorityId} does not exist");
        }
        
        var ticket = _mapper.Map<Ticket>(createTicketDto);
        ticket.CustomerId = customerId;
        ticket.CreatedAt = DateTime.UtcNow;
        
        var createdTicket = await _ticketRepository.AddAsync(ticket);
        
        var ticketWithDetails = await _ticketRepository.GetTicketByIdWithDetailsAsync(createdTicket.Id);
        return _mapper.Map<TicketDto>(ticketWithDetails);
    }
    
    public async Task<TicketDto?> UpdateTicketAsync(int id, UpdateTicketDto updateTicketDto)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);
        if (ticket == null)
            return null;
            
        // Validate Category if being updated
        if (updateTicketDto.CategoryId.HasValue)
        {
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == updateTicketDto.CategoryId.Value);
            if (!categoryExists)
            {
                throw new InvalidOperationException($"Category with id {updateTicketDto.CategoryId.Value} does not exist");
            }
            ticket.CategoryId = updateTicketDto.CategoryId.Value;
        }
        
        // Validate Priority if being updated
        if (updateTicketDto.PriorityId.HasValue)
        {
            var priorityExists = await _context.Priorities.AnyAsync(p => p.Id == updateTicketDto.PriorityId.Value);
            if (!priorityExists)
            {
                throw new InvalidOperationException($"Priority with id {updateTicketDto.PriorityId.Value} does not exist");
            }
            ticket.PriorityId = updateTicketDto.PriorityId.Value;
        }
        
        // Validate Status if being updated
        if (updateTicketDto.StatusId.HasValue)
        {
            var statusExists = await _context.TicketStatuses.AnyAsync(s => s.Id == updateTicketDto.StatusId.Value);
            if (!statusExists)
            {
                throw new InvalidOperationException($"Status with id {updateTicketDto.StatusId.Value} does not exist");
            }
            ticket.StatusId = updateTicketDto.StatusId.Value;
        }
            
        if (!string.IsNullOrEmpty(updateTicketDto.Title))
            ticket.Title = updateTicketDto.Title;
            
        if (!string.IsNullOrEmpty(updateTicketDto.Description))
            ticket.Description = updateTicketDto.Description;
            
        // Validate AssignedAgent if being updated
        if (updateTicketDto.AssignedAgentId != null)
        {
            // Check if it's being cleared (empty string)
            if (string.IsNullOrEmpty(updateTicketDto.AssignedAgentId))
            {
                ticket.AssignedAgentId = null;
            }
            else
            {
                // Validate that the user exists and is an Agent or Admin
                var agentExists = await _context.Users.AnyAsync(u => u.Id == updateTicketDto.AssignedAgentId);
                if (!agentExists)
                {
                    throw new InvalidOperationException($"User with id {updateTicketDto.AssignedAgentId} does not exist");
                }
                ticket.AssignedAgentId = updateTicketDto.AssignedAgentId;
            }
        }
            
        ticket.UpdatedAt = DateTime.UtcNow;
        
        await _ticketRepository.UpdateAsync(ticket);
        
        var updatedTicket = await _ticketRepository.GetTicketByIdWithDetailsAsync(id);
        return _mapper.Map<TicketDto>(updatedTicket);
    }
    
    public async Task<bool> DeleteTicketAsync(int id)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);
        if (ticket == null)
            return false;
            
        await _ticketRepository.DeleteAsync(ticket);
        
        return true;
    }
    
    public async Task<IEnumerable<TicketDto>> GetTicketsByCustomerIdAsync(string customerId)
    {
        var tickets = await _ticketRepository.GetTicketsByCustomerIdAsync(customerId);
        return _mapper.Map<IEnumerable<TicketDto>>(tickets);
    }
    
    public async Task<IEnumerable<TicketDto>> GetTicketsByAgentIdAsync(string agentId)
    {
        var tickets = await _ticketRepository.GetTicketsByAgentIdAsync(agentId);
        return _mapper.Map<IEnumerable<TicketDto>>(tickets);
    }
}
