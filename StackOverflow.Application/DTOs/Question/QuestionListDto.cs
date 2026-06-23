namespace StackOverflow.StackOverflow.Application.DTOs.Question;

public record QuestionListDto(
    Guid Id,
    string Title,
    string Description,
    string AuthorName,
    int AnswerCount,
    int VoteCount,
    IList<string> Tags,
    DateTime CreatedAt,
    int ViewCount
);