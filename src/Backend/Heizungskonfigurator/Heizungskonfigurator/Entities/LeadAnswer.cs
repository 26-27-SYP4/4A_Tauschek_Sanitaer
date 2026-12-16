namespace Heizungskonfigurator.Entities;

public class LeadAnswer
{
    public int Id { get; set; }
    public int LeadId { get; set; }
    public int QuestionRowId { get; set; }
    public string? Value { get; set; }
    public bool IsUnknown { get; set; }

    public Lead Lead { get; set; } = null!;
    public Question Question { get; set; } = null!;
}
