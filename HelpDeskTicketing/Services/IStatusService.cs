using HelpDeskTicketing.Models.DTOs;

namespace HelpDeskTicketing.Services;

public interface IStatusService
{
    Task<IEnumerable<StatusResponseDto>> GetAllStatusesAsync();
    Task<StatusResponseDto?> GetStatusByIdAsync(int id);
    Task<StatusResponseDto> CreateStatusAsync(CreateStatusDto statusDto);
    Task<StatusResponseDto?> UpdateStatusAsync(int id, UpdateStatusDto statusDto);
    Task<bool> DeleteStatusAsync(int id);
}
