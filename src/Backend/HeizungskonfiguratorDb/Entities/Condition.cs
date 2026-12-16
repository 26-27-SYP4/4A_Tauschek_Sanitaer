namespace Heizungskonfigurator.Entities;

public class Condition
{
    public int Id { get; set; }
    public int RuleRowId { get; set; }
    public int GroupNumber { get; set; }
    public string Key { get; set; } = null!;
    public string Operator { get; set; } = null!;
    public string Value { get; set; } = null!;

    public Rule Rule { get; set; } = null!;
}
