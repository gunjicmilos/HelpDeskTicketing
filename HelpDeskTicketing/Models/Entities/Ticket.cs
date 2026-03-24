namespace HelpDeskTicketing.Models.Entities;

public class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public int StatusId { get; set; }
    public int PriorityId { get; set; }
    public int CategoryId { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public string? AssignedAgentId { get; set; }
    public TicketStatus Status { get; set; } = null!;
    public Priority Priority { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public ApplicationUser Customer { get; set; } = null!;
    public ApplicationUser? AssignedAgent { get; set; }
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
