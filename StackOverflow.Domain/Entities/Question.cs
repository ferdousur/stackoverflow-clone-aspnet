namespace StackOverflow.StackOverflow.Domain.Entities;

public class Question
{
    public Guid Id { get; set; }
    public Guid UserProfileId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public UserProfile UserProfile { get; set; } = null!;
    public ICollection<Answer> Answers { get; set; } = [];
    public ICollection<QuestionVote> QuestionVotes { get; set; } = [];
    public ICollection<QuestionTag> QuestionTags { get; set; } = [];
}
