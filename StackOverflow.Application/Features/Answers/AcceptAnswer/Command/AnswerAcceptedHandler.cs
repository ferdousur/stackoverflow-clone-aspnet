
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Answer;
using StackOverflow.StackOverflow.Application.Interfaces;
using StackOverflow.StackOverflow.Application.Constants;
using StackOverflow.StackOverflow.Domain.Entities;
using ErrorOr;

namespace StackOverflow.StackOverflow.Application.Features.Answers.AcceptedAnswer.Command;

public class AcceptedAnswerHandler : ICommandHandler<AnswerAcceptedCommand, ErrorOr<AcceptAnswerResponseDto>>
{
    private readonly IRepository<Answer> _answerRepository;
    private readonly IRepository<Question> _quesitonRepository;
    private readonly IRepository<UserProfile> _userProfileRepository;


    public AcceptedAnswerHandler(IRepository<Answer> answerRepository,
            IRepository<Question> quesitonRepository, IRepository<UserProfile> userProfileRepository)
    {
        _answerRepository = answerRepository;
        _quesitonRepository = quesitonRepository;
        _userProfileRepository = userProfileRepository;
    }

    public async Task<ErrorOr<AcceptAnswerResponseDto>> Handle(AnswerAcceptedCommand request, CancellationToken cancellationToken)
    {
        var question = await _quesitonRepository.GetByIdAsync(request.QuestionId);

        if (question == null)
            return Error.NotFound("Question.NotFound", "Question not found!");

        // age permission check 
        if (question.UserProfileId != request.UserProfileId)
            return Error.Forbidden("Question.Forbidden", "Only question author can accept answer!");

        var answer = await _answerRepository.GetByIdAsync(request.AnswerId);

        if (answer == null)
            return Error.NotFound("Answer.NotFound", "Answer not found!");

        var userProfile = await _userProfileRepository.GetByIdAsync(request.UserProfileId);
        if (userProfile == null)
            return Error.NotFound("User.NotFound", "User Not Found");

        // tahole set koro
        answer.IsAccepted = true;
        userProfile.ReputationScore += (int)VoteMark.AcceptAnswer;
        await _answerRepository.SaveChangesAsync();
        await _userProfileRepository.SaveChangesAsync();
        return new AcceptAnswerResponseDto(question.Id, answer.Id);
    }
}