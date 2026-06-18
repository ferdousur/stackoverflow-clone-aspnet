
namespace StackOverflow.StackOverflow.Application.DTOs.Answer;

public record AcceptAnswerResponseDto(
    Guid QuestionId,
    Guid AnswerId
);