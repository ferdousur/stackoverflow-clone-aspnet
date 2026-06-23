namespace StackOverflow.StackOverflow.Application.DTOs.Question;

public record QuestionDetailDto(
    Guid Id,
    string Title,
    string Description,
    string AuthorName,
    int QuestionVoteCount,
    IList<string> Tags,
    DateTime CreatedAt,
    IList<AnswerDto> Answers,
    int ViewCount
);


public record AnswerDto(
    Guid Id,
    string AnswerContent,
    string AuthorName,
    bool IsAccepted,
    int VoteCount,
    DateTime CreatedAt
);