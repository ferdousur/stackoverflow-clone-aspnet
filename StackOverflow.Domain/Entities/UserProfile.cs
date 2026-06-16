namespace StackOverflow.StackOverflow.Domain.Entities;

public class UserProfile
{
    public Guid Id { get; set; }
    public Guid ApplicationUserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsActive { get; set; }
    public int ReputationScore { get; set; }
    public string? Bio { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public ICollection<Question> Questions { get; set; } = [];
    public ICollection<Answer> Answers { get; set; } = [];
    public ICollection<QuestionVote> QuestionVotes { get; set; } = [];
    public ICollection<AnswerVote> AnswerVotes { get; set; } = [];
}
