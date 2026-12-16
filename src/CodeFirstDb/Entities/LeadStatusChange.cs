namespace Heizungskonfigurator.Entities;

public class LeadStatusChange
{
    public int Id { get; set; }
    public int LeadId { get; set; }
    public string NewStatus { get; set; } = null!;
    public DateTime ChangedAt { get; set; }
    public int ChangedByUserId { get; set; }

    public Lead Lead { get; set; } = null!;
    public User ChangedByUser { get; set; } = null!;
}
