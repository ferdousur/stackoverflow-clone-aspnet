
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Answer;
using ErrorOr;
using StackOverflow.StackOverflow.Application.Interfaces;
using StackOverflow.StackOverflow.Domain.Entities;
using StackOverflow.StackOverflow.Application.Constants;

namespace StackOverflow.StackOverflow.Application.Features.Answers.AnswerVotes.Command;

public class AnswerUpVoteHandler : ICommandHandler<AnswerUpVoteCommand, ErrorOr<string>>
{
    private readonly IRepository<Answer> _answerRepository;
    private readonly IRepository<UserProfile> _userProfileRepository;
    private readonly IRepository<AnswerVote> _answervoteRepository;
    public AnswerUpVoteHandler(IRepository<Answer> repository,
            IRepository<UserProfile> userProfileRepository,
            IRepository<AnswerVote> answervoteRepository)
    {
        _answerRepository = repository;
        _userProfileRepository = userProfileRepository;
        _answervoteRepository = answervoteRepository;
    }

    public async Task<ErrorOr<string>> Handle(AnswerUpVoteCommand request, CancellationToken cancellationToken)
    {
        var answer = await _answerRepository.GetByIdAsync(request.AnswerId);
        if (answer == null)
            return Error.NotFound("Answer.NotFound", "Answer Not Found");

        var userProfile = await _userProfileRepository.GetByIdAsync(request.UserProfileId);
        if (userProfile == null)
            return Error.NotFound("User.NotFound", "User Not Found");

        if (answer.UserProfileId == request.UserProfileId)
            return Error.Forbidden("Vote.SelfVote", "Cannot vote on your own answer!");

        var existingUpVote = await _answervoteRepository
                    .GetByConditionAsync(v => v.AnswerId == request.AnswerId && v.UserProfileId == request.UserProfileId);

        if (existingUpVote != null && existingUpVote.UpVote == true)
            return Error.Conflict("UpVote.Duplicate", "Already Voted");

        if (existingUpVote != null && existingUpVote.DownVote == true)
        {
            existingUpVote.DownVote = false;
            existingUpVote.UpVote = true;
            userProfile.ReputationScore += (int)VoteMark.AnswerUpVote;
            await _answervoteRepository.SaveChangesAsync();
            await _userProfileRepository.SaveChangesAsync();
            return "Switched to UpVote!";
        }

        if (userProfile!.ReputationScore > 0)
            userProfile.ReputationScore += (int)VoteMark.AnswerUpVote;

        var vote = new AnswerVote
        {
            Id = Guid.CreateVersion7(),
            AnswerId = request.AnswerId,
            UserProfileId = request.UserProfileId,
            UpVote = true,
            DownVote = false
        };

        await _answervoteRepository.CreateAsync(vote);
        await _answervoteRepository.SaveChangesAsync();
        await _userProfileRepository.SaveChangesAsync();

        return "Answer UpVote Recorded Successfully";
    }
}