
using ErrorOr;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;

namespace StackOverflow.StackOverflow.Application.Features.Questions.QuestionVotes.Command;

public record QuestionDownVoteCommand(Guid UserProfileId, Guid QuestionId) : ICommand<ErrorOr<string>>;