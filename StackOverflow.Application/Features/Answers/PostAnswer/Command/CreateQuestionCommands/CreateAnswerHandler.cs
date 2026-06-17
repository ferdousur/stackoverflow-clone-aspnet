
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Answer;
using ErrorOr;
using StackOverflow.StackOverflow.Application.Interfaces;
using StackOverflow.StackOverflow.Domain.Entities;

namespace StackOverflow.StackOverflow.Application.Features.Answers.PostAnswer.Command.CreateAnswerCommands;

public class CreateAnswerHandler : ICommandHandler<CreateAnswerCommand, ErrorOr<AnswerResponseDto>>
{
    private readonly IRepository<Answer> _repository;
    public CreateAnswerHandler(IRepository<Answer> repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<AnswerResponseDto>> Handle(CreateAnswerCommand request, CancellationToken cancellationToken)
    {
        var question = await _repository.GetByIdAsync(request.QuestionId);
        if (question == null)
            return Error.NotFound("Question.NotFound", "Question not found!");

        var answer = new Answer
        {
            Id = Guid.CreateVersion7(),
            QuestionId = question.Id,
            UserProfileId = request.UserProfileId,
            AnswerContent = request.AnswerContent,
            IsAccepted = false,
        };
        await _repository.CreateAsync(answer);
        await _repository.SaveChangesAsync();

        var answerResponse = new AnswerResponseDto
        (
            answer.Id,
            answer.AnswerContent,
            answer.IsAccepted
        );

        return answerResponse;
    }
}