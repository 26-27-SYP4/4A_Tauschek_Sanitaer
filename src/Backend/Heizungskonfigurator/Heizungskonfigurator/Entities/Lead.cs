namespace Heizungskonfigurator.Entities;

public class Lead
{
    public int Id { get; set; }
    public int CatalogVersionId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Street { get; set; }
    public string? PostalCode { get; set; }
    public string? City { get; set; }
    public DateTime PrivacyConsentAt { get; set; }
    public string? Remarks { get; set; }
    public string? HeatingSystem { get; set; }
    public bool NeedsConsultation { get; set; }
    public decimal? CostMin { get; set; }
    public decimal? CostMax { get; set; }
    public string Status { get; set; } = null!;
    public string Priority { get; set; } = null!;
    public string? LostReason { get; set; }
    public int? AssignedUserId { get; set; }
    public string? ExistingCustomerId { get; set; }

    public CatalogVersion CatalogVersion { get; set; } = null!;
    public User? AssignedUser { get; set; }
    public ICollection<LeadAnswer> Answers { get; set; } = new List<LeadAnswer>();
    public ICollection<LeadRuleHit> RuleHits { get; set; } = new List<LeadRuleHit>();
    public ICollection<LeadComponent> Components { get; set; } = new List<LeadComponent>();
    public ICollection<LeadStatusChange> StatusChanges { get; set; } = new List<LeadStatusChange>();
    public ICollection<NotificationAttempt> NotificationAttempts { get; set; } = new List<NotificationAttempt>();
}
