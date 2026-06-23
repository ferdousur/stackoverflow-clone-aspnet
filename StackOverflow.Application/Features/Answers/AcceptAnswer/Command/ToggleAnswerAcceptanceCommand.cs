
using ErrorOr;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Answer;

namespace StackOverflow.StackOverflow.Application.Features.Answers.AcceptedAnswer.Command;

public record ToggleAnswerAcceptanceCommand(Guid QuestionId, Guid AnswerId, Guid UserProfileId) : ICommand<ErrorOr<ToggleAnswerAcceptanceDto>>;