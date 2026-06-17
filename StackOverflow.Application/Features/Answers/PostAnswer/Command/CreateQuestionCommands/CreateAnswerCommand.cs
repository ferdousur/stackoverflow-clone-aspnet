
using ErrorOr;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Answer;

namespace StackOverflow.StackOverflow.Application.Features.Answers.PostAnswer.Command.CreateAnswerCommands;

public record CreateAnswerCommand(string AnswerContent, Guid QuestionId, Guid UserProfileId) : ICommand<ErrorOr<AnswerResponseDto>>;