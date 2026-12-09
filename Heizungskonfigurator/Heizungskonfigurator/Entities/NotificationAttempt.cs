namespace Heizungskonfigurator.Entities;

public class NotificationAttempt
{
    public int Id { get; set; }
    public int LeadId { get; set; }
    public int RecipientUserId { get; set; }
    public string Channel { get; set; } = null!;
    public DateTime AttemptedAt { get; set; }
    public bool Succeeded { get; set; }
    public string? Error { get; set; }

    public Lead Lead { get; set; } = null!;
    public User RecipientUser { get; set; } = null!;
}
