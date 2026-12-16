namespace Heizungskonfigurator.Entities;

public class Component
{
    public int Id { get; set; }
    public string ArticleNumber { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Text { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Rule> Rules { get; set; } = new List<Rule>();
    public ICollection<LeadComponent> LeadComponents { get; set; } = new List<LeadComponent>();
}
