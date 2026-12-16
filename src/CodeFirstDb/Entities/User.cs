namespace Heizungskonfigurator.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string Role { get; set; } = null!;
    public bool NotificationsEnabled { get; set; }

    public ICollection<CatalogVersion> PublishedCatalogVersions { get; set; } = new List<CatalogVersion>();
    public ICollection<Lead> AssignedLeads { get; set; } = new List<Lead>();
    public ICollection<LeadStatusChange> LeadStatusChanges { get; set; } = new List<LeadStatusChange>();
    public ICollection<NotificationAttempt> NotificationAttempts { get; set; } = new List<NotificationAttempt>();
}
