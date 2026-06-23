
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using ErrorOr;
using StackOverflow.StackOverflow.Application.Interfaces;
using StackOverflow.StackOverflow.Domain.Entities;
using StackOverflow.StackOverflow.Application.Constants;

namespace StackOverflow.StackOverflow.Application.Features.Questions.QuestionVotes.Command;

public class QuestionUpVoteHandler : ICommandHandler<QuestionUpVoteCommand, ErrorOr<string>>
{
    private readonly IRepository<Question> _quesitonRepository;
    private readonly IRepository<UserProfile> _userProfileRepository;
    private readonly IRepository<QuestionVote> _questionvoteRepository;
    public QuestionUpVoteHandler(IRepository<Question> quesitonRepository, IRepository<UserProfile> userProfileRepository, IRepository<QuestionVote> questionvoteRepository)
    {
        _quesitonRepository = quesitonRepository;
        _userProfileRepository = userProfileRepository;
        _questionvoteRepository = questionvoteRepository;
    }

    public async Task<ErrorOr<string>> Handle(QuestionUpVoteCommand request, CancellationToken cancellationToken)
    {
        var question = await _quesitonRepository.GetByIdAsync(request.QuestionId);
        if (question == null)
            return Error.NotFound("Question.NotFound", "Question Not Found");

        var userProfile = await _userProfileRepository.GetByIdAsync(question.UserProfileId);

        if (userProfile == null)
            return Error.NotFound("User.NotFound", "User Not Found");

        if (question.UserProfileId == request.UserProfileId)
            return Error.Forbidden("Vote.SelfVote", "Cannot vote on your own question!");

        var existingVote = await _questionvoteRepository
                    .GetByConditionAsync(v => v.QuestionId == request.QuestionId
                    && v.UserProfileId == request.UserProfileId);

        if (existingVote != null && existingVote.UpVote == true)
            return Error.Conflict("UpVote.Duplicate", "Already Up Voted");

        if (existingVote != null && existingVote.DownVote == true)
        {
            existingVote.DownVote = false;
            existingVote.UpVote = true;
            userProfile!.ReputationScore += (int)VoteMark.QuestionUpVote;
            await _questionvoteRepository.SaveChangesAsync();
            await _userProfileRepository.SaveChangesAsync();
            return "Switched to UpVote";
        }

        userProfile!.ReputationScore += (int)VoteMark.QuestionUpVote;
        var vote = new QuestionVote
        {
            Id = Guid.CreateVersion7(),
            QuestionId = request.QuestionId,
            UserProfileId = request.UserProfileId,
            UpVote = true,
            DownVote = false
        };
        await _questionvoteRepository.CreateAsync(vote);
        await _questionvoteRepository.SaveChangesAsync();
        await _userProfileRepository.SaveChangesAsync();
        return "Question Up Vote Recorded Successfully";
    }
}