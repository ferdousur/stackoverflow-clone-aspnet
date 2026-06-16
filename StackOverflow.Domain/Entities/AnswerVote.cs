
namespace StackOverflow.StackOverflow.Domain.Entities;

public class AnswerVote
{
    public Guid Id { get; set; }
    public Guid UserProfileId { get; set; }
    public Guid AnswerId { get; set; }
    public bool UpVote { get; set; }
    public bool DownVote { get; set; }
    public Answer Answer { get; set; } = null!;
    public UserProfile UserProfile { get; set; } = null!;
}