
namespace StackOverflow.StackOverflow.Application.DTOs.Answer;

public record AnswerResponseDto(
    Guid AnswerId, string Answer, bool IsAccepted
);