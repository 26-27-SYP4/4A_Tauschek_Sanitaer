namespace Heizungskonfigurator.Entities;

public class Rule
{
    public int Id { get; set; }
    public int CatalogVersionId { get; set; }
    public Guid RuleId { get; set; }
    public string Name { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public string ActionType { get; set; } = null!;
    public int? ComponentId { get; set; }
    public int? FixedQuantity { get; set; }
    public Guid? TargetQuestionId { get; set; }
    public string? HintText { get; set; }

    public CatalogVersion CatalogVersion { get; set; } = null!;
    public Component? Component { get; set; }
    public ICollection<Condition> Conditions { get; set; } = new List<Condition>();
    public ICollection<LeadRuleHit> LeadRuleHits { get; set; } = new List<LeadRuleHit>();
}
