using FluentValidation;

namespace StackOverflow.StackOverflow.Application.Features.Answers.PostAnswer.Command.CreateQuestionCommands;

public class CreateAnswerCommandValidator : AbstractValidator<CreateAnswerCommand>
{
    public CreateAnswerCommandValidator()
    {
        RuleFor(x => x.AnswerContent)
            .NotEmpty().WithMessage("Content is required");
    }
}