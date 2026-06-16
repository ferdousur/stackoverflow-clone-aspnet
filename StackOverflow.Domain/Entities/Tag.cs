namespace StackOverflow.StackOverflow.Domain.Entities;

public class Tag
{
    public Guid Id { get; set; }
    public string TagName { get; set; } = string.Empty;
    public ICollection<QuestionTag> QuestionTags { get; set; } = [];
}
