namespace StackOverflow.Host.Questions.PostQuestion.Query.GetQuestionsList;

public record QuestionListDto
{
    public string Title { get; init; } = string.Empty;
    public string AnswerShortDescription { get; init; } = string.Empty;
    public int AnswerCount { get; init; }
    // public int ViewCount { get; init; } /later after redis configure
    public List<string> Tags { get; init; } = new();
}