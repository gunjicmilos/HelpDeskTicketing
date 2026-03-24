namespace HelpDeskTicketing.Models.DTOs;

public class CommentDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string UserName { get; set; } = string.Empty;
}

public class CreateCommentDto
{
    public string Text { get; set; } = string.Empty;
    public int TicketId { get; set; }
}

public class UpdateCommentDto
{
    public string Text { get; set; } = string.Empty;
}
