using HelpDeskTicketing.Data.Repositories;
using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Models.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace HelpDeskTicketing.Services;

public class StatusService : IStatusService
{
    private readonly IRepository<TicketStatus> _statusRepository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<StatusService> _logger;
    private const string StatusesCacheKey = "all_statuses";
    
    public StatusService(
        IRepository<TicketStatus> statusRepository,
        IMemoryCache cache,
        ILogger<StatusService> logger)
    {
        _statusRepository = statusRepository;
        _cache = cache;
        _logger = logger;
    }
    
    public async Task<IEnumerable<StatusResponseDto>> GetAllStatusesAsync()
    {
        // Check cache first
        if (_cache.TryGetValue(StatusesCacheKey, out IEnumerable<StatusResponseDto>? cachedStatuses) && cachedStatuses != null)
        {
            _logger.LogInformation("Returning cached statuses");
            return cachedStatuses;
        }
        
        var statuses = (await _statusRepository.GetAllAsync()).ToList();
        
        var statusDtos = statuses.Select(s => new StatusResponseDto
        {
            Id = s.Id,
            Name = s.Name
        }).ToList();
        
        // Cache for 24 hours (statuses rarely change)
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromHours(24));
            
        _cache.Set(StatusesCacheKey, statusDtos, cacheOptions);
        _logger.LogInformation("Cached {Count} statuses", statusDtos.Count);
        
        return statusDtos;
    }
    
    public async Task<StatusResponseDto?> GetStatusByIdAsync(int id)
    {
        var status = await _statusRepository.GetByIdAsync(id);
        
        if (status == null)
            return null;
            
        return new StatusResponseDto
        {
            Id = status.Id,
            Name = status.Name
        };
    }
    
    public async Task<StatusResponseDto> CreateStatusAsync(CreateStatusDto statusDto)
    {
        var status = new TicketStatus
        {
            Name = statusDto.Name
        };
        
        var createdStatus = await _statusRepository.AddAsync(status);
        
        _cache.Remove(StatusesCacheKey);
        _logger.LogInformation("Status created and cache invalidated: {StatusName}", status.Name);
        
        return new StatusResponseDto
        {
            Id = createdStatus.Id,
            Name = createdStatus.Name
        };
    }
    
    public async Task<StatusResponseDto?> UpdateStatusAsync(int id, UpdateStatusDto statusDto)
    {
        var existingStatus = await _statusRepository.GetByIdAsync(id);
        if (existingStatus == null)
            return null;
            
        existingStatus.Name = statusDto.Name;
        
        await _statusRepository.UpdateAsync(existingStatus);
        
        _cache.Remove(StatusesCacheKey);
        _logger.LogInformation("Status updated and cache invalidated: {StatusId}", id);
        
        return new StatusResponseDto
        {
            Id = existingStatus.Id,
            Name = existingStatus.Name
        };
    }
    
    public async Task<bool> DeleteStatusAsync(int id)
    {
        var status = await _statusRepository.GetByIdAsync(id);
        if (status == null)
            return false;
            
        await _statusRepository.DeleteAsync(status);
        
        _cache.Remove(StatusesCacheKey);
        _logger.LogInformation("Status deleted and cache invalidated: {StatusId}", id);
        
        return true;
    }
}
