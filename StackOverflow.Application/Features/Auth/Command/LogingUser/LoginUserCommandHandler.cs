

using ErrorOr;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Auth;
using StackOverflow.StackOverflow.Application.Interfaces;

namespace StackOverflow.StackOverflow.Application.Features.User.Command.RegisterUser;

public class LogingUserCommandHandler : ICommandHandler<LoginUserCommand, ErrorOr<AuthResponse>>
{
    private readonly IUserService _userService;
    public LogingUserCommandHandler(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<ErrorOr<AuthResponse>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var dto = new LoginDto
        (
            request.UserName, request.Password
        );

        var result = await _userService.LoginAsync(dto);

        return result;
    }
}