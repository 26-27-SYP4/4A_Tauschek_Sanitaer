namespace Heizungskonfigurator.Entities;

public class Question
{
    public int Id { get; set; }
    public int CatalogVersionId { get; set; }
    public Guid QuestionId { get; set; }
    public string Key { get; set; } = null!;
    public string Text { get; set; } = null!;
    public string AnswerType { get; set; } = null!;
    public string? HelpText { get; set; }
    public bool AllowUnknown { get; set; }
    public string? DefaultValue { get; set; }
    public string? Unit { get; set; }
    public decimal? Min { get; set; }
    public decimal? Max { get; set; }
    public int Position { get; set; }
    public bool IsActive { get; set; } = true;

    public CatalogVersion CatalogVersion { get; set; } = null!;
    public ICollection<AnswerOption> AnswerOptions { get; set; } = new List<AnswerOption>();
    public ICollection<LeadAnswer> LeadAnswers { get; set; } = new List<LeadAnswer>();
}
