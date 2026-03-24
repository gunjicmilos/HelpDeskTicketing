using System.ComponentModel.DataAnnotations;

namespace HelpDeskTicketing.Models.DTOs;

public class PriorityResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int UrgencyLevel { get; set; }
}

public class CreatePriorityDto
{
    [Required(ErrorMessage = "Priority name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Priority name must be between 2 and 50 characters")]
    public string Name { get; set; } = string.Empty;
    
    [Range(1, 10, ErrorMessage = "Urgency level must be between 1 and 10")]
    public int UrgencyLevel { get; set; }
}

public class UpdatePriorityDto
{
    [Required(ErrorMessage = "Priority name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Priority name must be between 2 and 50 characters")]
    public string Name { get; set; } = string.Empty;
    
    [Range(1, 10, ErrorMessage = "Urgency level must be between 1 and 10")]
    public int UrgencyLevel { get; set; }
}
