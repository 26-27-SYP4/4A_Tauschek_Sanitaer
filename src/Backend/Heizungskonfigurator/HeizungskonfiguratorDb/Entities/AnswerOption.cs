namespace Heizungskonfigurator.Entities;

public class AnswerOption
{
    public int Id { get; set; }
    public int QuestionRowId { get; set; }
    public string Text { get; set; } = null!;
    public int Position { get; set; }

    public Question Question { get; set; } = null!;
}
