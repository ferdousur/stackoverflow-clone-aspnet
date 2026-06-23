
namespace StackOverflow.StackOverflow.Application.DTOs.Answer;

public record ToggleAnswerAcceptanceDto(
    string MarkAs,
    Guid QuestionId,
    Guid AnswerId
);