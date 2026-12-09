namespace Heizungskonfigurator.Entities;

public class CatalogVersion
{
    public int Id { get; set; }
    public int? VersionNumber { get; set; }
    public string Status { get; set; } = "Draft";
    public DateTime? PublishedAt { get; set; }
    public int? PublishedByUserId { get; set; }
    public string? Comment { get; set; }

    public User? PublishedByUser { get; set; }
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<Rule> Rules { get; set; } = new List<Rule>();
    public ICollection<Lead> Leads { get; set; } = new List<Lead>();
}
