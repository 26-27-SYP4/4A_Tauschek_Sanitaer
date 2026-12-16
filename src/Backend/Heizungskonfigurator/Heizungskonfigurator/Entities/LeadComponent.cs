namespace Heizungskonfigurator.Entities;

public class LeadComponent
{
    public int Id { get; set; }
    public int LeadId { get; set; }
    public int ComponentId { get; set; }
    public string Name { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal Price { get; set; }

    public Lead Lead { get; set; } = null!;
    public Component Component { get; set; } = null!;
}
