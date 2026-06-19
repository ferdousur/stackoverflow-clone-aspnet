namespace StackOverflow.StackOverflow.Domain.Entities;

public class Answer
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public Guid UserProfileId { get; set; }
    public string AnswerContent { get; set; } = string.Empty;
    public bool IsAccepted { get; set; }
    public DateTime CreatedAt { get; set; }
    public Question Question { get; set; } = null!;
    public ICollection<AnswerVote> AnswerVotes { get; set; } = [];
    public UserProfile UserProfile { get; set; } = null!;
}