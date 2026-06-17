
namespace StackOverflow.StackOverflow.Application.DTOs.Question;

public record class PostQuestionDto(string Title, string Description, IList<string> TagsNames);