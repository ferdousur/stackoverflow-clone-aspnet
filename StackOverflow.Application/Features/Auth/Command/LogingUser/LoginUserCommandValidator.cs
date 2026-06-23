using FluentValidation;
using StackOverflow.StackOverflow.Application.Features.User.Command.RegisterUser;

namespace StackOverflow.StackOverflow.Application.Features.Auth.Command.LogingUser;

public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("Username or email is required");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");
    }
}