
namespace StackOverflow.StackOverflow.Domain.Entities;

public class QuestionVote
{
    public Guid Id { get; set; }
    public Guid UserProfileId { get; set; }
    public Guid QuestionId { get; set; }
    public bool UpVote { get; set; }
    public bool DownVote { get; set; }
    public Question Question { get; set; } = null!;
    public UserProfile UserProfile { get; set; } = null!;
}