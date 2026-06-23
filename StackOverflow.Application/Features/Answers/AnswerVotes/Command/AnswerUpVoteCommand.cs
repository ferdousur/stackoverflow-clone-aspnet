
using ErrorOr;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;

namespace StackOverflow.StackOverflow.Application.Features.Answers.AnswerVotes.Command;

public record AnswerUpVoteCommand(Guid UserProfileId, Guid AnswerId) : ICommand<ErrorOr<string>>;