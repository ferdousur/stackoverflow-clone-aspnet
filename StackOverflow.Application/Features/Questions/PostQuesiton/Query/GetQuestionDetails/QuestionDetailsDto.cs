namespace StackOverflow.Host.Questions.PostQuestion.Query.GetQuestionDetails;

public record QuestionDetailsDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string FullDescription { get; init; } = string.Empty;
    public string AuthorName { get; init; } = string.Empty;
    public int QuestionVotes { get; init; }
    // public int ViewCount { get; init; } // Redis
    public List<string> Tags { get; init; } = new();
    public List<AnswerItemDto> Answers { get; init; } = new();
}

public record AnswerItemDto
{
    public Guid Id { get; init; }
    public string Content { get; init; } = string.Empty;
    public string AuthorName { get; init; } = string.Empty;
    public int AnswerVotes { get; init; }
    public bool IsAccepted { get; init; }
}