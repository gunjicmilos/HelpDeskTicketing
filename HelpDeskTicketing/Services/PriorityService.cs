using HelpDeskTicketing.Data.Repositories;
using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Models.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace HelpDeskTicketing.Services;

public class PriorityService : IPriorityService
{
    private readonly IRepository<Priority> _priorityRepository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<PriorityService> _logger;
    private const string PrioritiesCacheKey = "all_priorities";
    
    public PriorityService(
        IRepository<Priority> priorityRepository,
        IMemoryCache cache,
        ILogger<PriorityService> logger)
    {
        _priorityRepository = priorityRepository;
        _cache = cache;
        _logger = logger;
    }
    
    public async Task<IEnumerable<PriorityResponseDto>> GetAllPrioritiesAsync()
    {
        if (_cache.TryGetValue(PrioritiesCacheKey, out IEnumerable<PriorityResponseDto>? cachedPriorities) && cachedPriorities != null)
        {
            _logger.LogInformation("Returning cached priorities");
            return cachedPriorities;
        }
        
        var priorities = (await _priorityRepository.GetAllAsync()).ToList();
        
        var priorityDtos = priorities.Select(p => new PriorityResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            UrgencyLevel = p.UrgencyLevel
        }).ToList();
        
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromHours(24));
            
        _cache.Set(PrioritiesCacheKey, priorityDtos, cacheOptions);
        _logger.LogInformation("Cached {Count} priorities", priorityDtos.Count);
        
        return priorityDtos;
    }
    
    public async Task<PriorityResponseDto?> GetPriorityByIdAsync(int id)
    {
        var priority = await _priorityRepository.GetByIdAsync(id);
        
        if (priority == null)
            return null;
            
        return new PriorityResponseDto
        {
            Id = priority.Id,
            Name = priority.Name,
            UrgencyLevel = priority.UrgencyLevel
        };
    }
    
    public async Task<PriorityResponseDto> CreatePriorityAsync(CreatePriorityDto priorityDto)
    {
        var priority = new Priority
        {
            Name = priorityDto.Name,
            UrgencyLevel = priorityDto.UrgencyLevel
        };
        
        var createdPriority = await _priorityRepository.AddAsync(priority);
        
        _cache.Remove(PrioritiesCacheKey);
        _logger.LogInformation("Priority created and cache invalidated: {PriorityName}", priority.Name);
        
        return new PriorityResponseDto
        {
            Id = createdPriority.Id,
            Name = createdPriority.Name,
            UrgencyLevel = createdPriority.UrgencyLevel
        };
    }
    
    public async Task<PriorityResponseDto?> UpdatePriorityAsync(int id, UpdatePriorityDto priorityDto)
    {
        var existingPriority = await _priorityRepository.GetByIdAsync(id);
        if (existingPriority == null)
            return null;
            
        existingPriority.Name = priorityDto.Name;
        existingPriority.UrgencyLevel = priorityDto.UrgencyLevel;
        
        await _priorityRepository.UpdateAsync(existingPriority);
        
        _cache.Remove(PrioritiesCacheKey);
        _logger.LogInformation("Priority updated and cache invalidated: {PriorityId}", id);
        
        return new PriorityResponseDto
        {
            Id = existingPriority.Id,
            Name = existingPriority.Name,
            UrgencyLevel = existingPriority.UrgencyLevel
        };
    }
    
    public async Task<bool> DeletePriorityAsync(int id)
    {
        var priority = await _priorityRepository.GetByIdAsync(id);
        if (priority == null)
            return false;
            
        await _priorityRepository.DeleteAsync(priority);
        
        _cache.Remove(PrioritiesCacheKey);
        _logger.LogInformation("Priority deleted and cache invalidated: {PriorityId}", id);
        
        return true;
    }
}
