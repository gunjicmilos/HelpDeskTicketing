using System.ComponentModel.DataAnnotations;

namespace HelpDeskTicketing.Models.DTOs;

public class StatusResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CreateStatusDto
{
    [Required(ErrorMessage = "Status name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Status name must be between 2 and 50 characters")]
    public string Name { get; set; } = string.Empty;
}

public class UpdateStatusDto
{
    [Required(ErrorMessage = "Status name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Status name must be between 2 and 50 characters")]
    public string Name { get; set; } = string.Empty;
}
