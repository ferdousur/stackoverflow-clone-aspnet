
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.Interfaces;
using StackOverflow.StackOverflow.Application.Constants;
using StackOverflow.StackOverflow.Domain.Entities;
using ErrorOr;

namespace StackOverflow.StackOverflow.Application.Features.Questions.QuestionVotes.Command;

public class QuestionDownVoteHandler : ICommandHandler<QuestionDownVoteCommand, ErrorOr<string>>
{
    private readonly IRepository<Question> _quesitonRepository;
    private readonly IRepository<UserProfile> _userProfileRepository;
    private readonly IRepository<QuestionVote> _questionvoteRepository;
    public QuestionDownVoteHandler(IRepository<Question> quesitonRepository, IRepository<UserProfile> userProfileRepository, IRepository<QuestionVote> questionvoteRepository)
    {
        _quesitonRepository = quesitonRepository;
        _userProfileRepository = userProfileRepository;
        _questionvoteRepository = questionvoteRepository;
    }

    public async Task<ErrorOr<string>> Handle(QuestionDownVoteCommand request, CancellationToken cancellationToken)
    {
        var question = await _quesitonRepository.GetByIdAsync(request.QuestionId);
        if (question == null)
            return Error.NotFound("Question.Notfound", "Question Not Found");

        var userProfile = await _userProfileRepository.GetByIdAsync(question.UserProfileId);
        if (userProfile == null)
            return Error.NotFound("User.NotFound", "User Not Found");

        if (question.UserProfileId == request.UserProfileId)
            return Error.Forbidden("Vote.SelfVote", "Cannot vote on your own question!");

        var existingVote = await _questionvoteRepository
                   .GetByConditionAsync(v => v.QuestionId == request.QuestionId
                   && v.UserProfileId == request.UserProfileId);

        if (existingVote != null && existingVote.DownVote == true)
            return Error.Conflict("DownVote.Duplicate", "Already Down Voted");

        if (existingVote != null && existingVote.UpVote == true)
        {
            existingVote.UpVote = false;
            existingVote.DownVote = true;
            userProfile!.ReputationScore -= (int)VoteMark.QuestionDownVote;
            await _questionvoteRepository.SaveChangesAsync();
            await _userProfileRepository.SaveChangesAsync();
            return "Switched to Down Vote";
        }

        if (userProfile!.ReputationScore > 0)
            userProfile!.ReputationScore -= (int)VoteMark.QuestionDownVote;
        var vote = new QuestionVote
        {
            Id = Guid.CreateVersion7(),
            QuestionId = request.QuestionId,
            UserProfileId = request.UserProfileId,
            UpVote = false,
            DownVote = true
        };
        await _questionvoteRepository.CreateAsync(vote);
        await _questionvoteRepository.SaveChangesAsync();
        await _userProfileRepository.SaveChangesAsync();
        return "Question down Vote Recorded Successfully";
    }
}

