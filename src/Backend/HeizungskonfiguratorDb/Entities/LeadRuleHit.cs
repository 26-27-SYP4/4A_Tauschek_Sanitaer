namespace Heizungskonfigurator.Entities;

public class LeadRuleHit
{
    public int Id { get; set; }
    public int LeadId { get; set; }
    public int RuleRowId { get; set; }

    public Lead Lead { get; set; } = null!;
    public Rule Rule { get; set; } = null!;
}
