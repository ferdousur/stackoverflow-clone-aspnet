
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Answer;
using StackOverflow.StackOverflow.Application.Interfaces;
using StackOverflow.StackOverflow.Domain.Entities;
using ErrorOr;

namespace StackOverflow.StackOverflow.Application.Features.Answers.PostAnswer.Command;

public class CreateAnswerHandler : ICommandHandler<CreateAnswerCommand, ErrorOr<AnswerResponseDto>>
{
    private readonly IRepository<Question> _questionRepository;
    private readonly IRepository<Answer> _answerRepository;

    public CreateAnswerHandler(IRepository<Question> questionrepository,
            IRepository<Answer> answerRepository)
    {
        _questionRepository = questionrepository;
        _answerRepository = answerRepository;
    }

    public async Task<ErrorOr<AnswerResponseDto>> Handle(CreateAnswerCommand request, CancellationToken cancellationToken)
    {
        var question = await _questionRepository.GetByIdAsync(request.QuestionId);
        if (question == null)
            return Error.NotFound("Question.NotFound", "Question not found!");

        if (question.UserProfileId == request.UserProfileId)
            return Error.Forbidden("Answer.SelfAnswer", "Cannot answer your own question!");

        var answer = new Answer
        {
            Id = Guid.CreateVersion7(),
            QuestionId = question.Id,
            UserProfileId = request.UserProfileId,
            AnswerContent = request.AnswerContent,
            IsAccepted = false,
            CreatedAt = DateTime.UtcNow
        };
        await _answerRepository.CreateAsync(answer);
        await _answerRepository.SaveChangesAsync();

        var answerResponse = new AnswerResponseDto
        (
            answer.Id,
            answer.AnswerContent,
            answer.IsAccepted
        );

        return answerResponse;
    }
}