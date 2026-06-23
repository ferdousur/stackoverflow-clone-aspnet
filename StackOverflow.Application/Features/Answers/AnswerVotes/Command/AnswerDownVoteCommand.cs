
using ErrorOr;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;

namespace StackOverflow.StackOverflow.Application.Features.Answers.AnswerVotes.Command.AnswerUpVote;

public record AnswerDownVoteCommand(Guid UserProfileId, Guid AnswerId) : ICommand<ErrorOr<string>>;