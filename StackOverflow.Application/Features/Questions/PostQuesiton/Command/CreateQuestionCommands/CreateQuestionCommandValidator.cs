using FluentValidation;
using StackOverflow.StackOverflow.Application.Features.Questions.PostQuestion.Command.CreateQuestionCommand;

namespace StackOverflow.StackOverflow.Application.Features.Questions.PostQuesiton.Command.CreateQuestionCommands;

public class CreateQuestionCommandValidator : AbstractValidator<CreateQuestionCommand>
{
    public CreateQuestionCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MinimumLength(10).WithMessage("Title must be at least 10 characters")
            .MaximumLength(150).WithMessage("Title must not exceed 150 characters");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MinimumLength(20).WithMessage("Description must be at least 20 characters");

        RuleFor(x => x.TagsNames)
            .NotEmpty().WithMessage("At least one tag is required")
            .Must(tags => tags.Count <= 5).WithMessage("Maximum 5 tags allowed");
    }
}