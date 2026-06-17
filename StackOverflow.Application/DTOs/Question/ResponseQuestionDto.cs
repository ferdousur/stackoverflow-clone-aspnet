
namespace StackOverflow.StackOverflow.Application.DTOs.Question;

public record QuestionResponseDto(
    Guid Id,
    string Title,
    string Description,
    string AskedBy,
    DateTime CreatedAt,
    IList<string> Tags
);