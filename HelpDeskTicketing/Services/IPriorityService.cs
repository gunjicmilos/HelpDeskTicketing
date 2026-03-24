using HelpDeskTicketing.Models.DTOs;

namespace HelpDeskTicketing.Services;

public interface IPriorityService
{
    Task<IEnumerable<PriorityResponseDto>> GetAllPrioritiesAsync();
    Task<PriorityResponseDto?> GetPriorityByIdAsync(int id);
    Task<PriorityResponseDto> CreatePriorityAsync(CreatePriorityDto priorityDto);
    Task<PriorityResponseDto?> UpdatePriorityAsync(int id, UpdatePriorityDto priorityDto);
    Task<bool> DeletePriorityAsync(int id);
}
