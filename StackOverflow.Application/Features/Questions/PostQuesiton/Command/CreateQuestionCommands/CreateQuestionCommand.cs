using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Question;
using ErrorOr;

namespace StackOverflow.StackOverflow.Application.Features.Questions.PostQuestion.Command.CreateQuestionCommand;

public record CreateQuestionCommand(string Title, string Description, Guid UserProfileId, IList<string> TagsNames) : ICommand<ErrorOr<PostQuestionDto>>;