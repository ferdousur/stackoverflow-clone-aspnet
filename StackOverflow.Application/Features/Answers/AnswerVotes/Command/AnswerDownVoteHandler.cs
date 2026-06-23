
using StackOverflow.StackOverflow.Application.Features.Answers.AnswerVotes.Command.AnswerUpVote;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.Interfaces;
using StackOverflow.StackOverflow.Application.Constants;
using StackOverflow.StackOverflow.Domain.Entities;
using ErrorOr;

namespace StackOverflow.StackOverflow.Application.Features.Answers.AnswerVotes.Command;

public class AnswerDownVoteHandler : ICommandHandler<AnswerDownVoteCommand, ErrorOr<string>>
{
    private readonly IRepository<Answer> _answerRepository;
    private readonly IRepository<UserProfile> _userProfileRepository;
    private readonly IRepository<AnswerVote> _voteRepository;
    public AnswerDownVoteHandler(IRepository<Answer> repository, IRepository<UserProfile> userProfileRepository, IRepository<AnswerVote> voteRepository)
    {
        _answerRepository = repository;
        _userProfileRepository = userProfileRepository;
        _voteRepository = voteRepository;
    }

    public async Task<ErrorOr<string>> Handle(AnswerDownVoteCommand request, CancellationToken cancellationToken)
    {
        var answer = await _answerRepository.GetByIdAsync(request.AnswerId);
        if (answer == null)
            return Error.NotFound("Answer.Notfound", "Answer Not Found");

        var existingVote = await _voteRepository.GetByConditionAsync(v => v.AnswerId == request.AnswerId
                && v.UserProfileId == request.UserProfileId);


        //Already DownVoted
        if (existingVote != null && existingVote.DownVote == true)
        {
            return Error.Conflict("Vote.Duplicate", "Already Down Voted");
        }

        var userProfile = await _userProfileRepository.GetByIdAsync(request.UserProfileId);

        if (userProfile == null)
        {
            return Error.NotFound("User.NotFound", "User Not Found");
        }

        if (answer.UserProfileId == request.UserProfileId)
            return Error.Forbidden("Vote.SelfVote", "Cannot vote on your own answer!");

        //UpVote ache, switch to DownVote
        if (existingVote != null && existingVote!.UpVote == true)
        {
            existingVote.UpVote = false;
            existingVote.DownVote = true;
            userProfile!.ReputationScore -= (int)VoteMark.AnswerDownVote;
            await _voteRepository.SaveChangesAsync();
            await _userProfileRepository.SaveChangesAsync();
            return "Switched to downvote!";
        }

        //fresh vote
        if (userProfile!.ReputationScore > 0)
            userProfile.ReputationScore -= (int)VoteMark.AnswerDownVote;

        //save new answer vote
        var vote = new AnswerVote
        {
            Id = Guid.CreateVersion7(),
            AnswerId = request.AnswerId,
            UserProfileId = request.UserProfileId,
            UpVote = false,
            DownVote = true
        };

        await _voteRepository.CreateAsync(vote);
        await _userProfileRepository.SaveChangesAsync();
        return "Answer Down Vote Recorded Successfully";
    }
}