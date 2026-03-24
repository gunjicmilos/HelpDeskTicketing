namespace HelpDeskTicketing.Models.Entities;

public class Comment
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int TicketId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public Ticket Ticket { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
}
