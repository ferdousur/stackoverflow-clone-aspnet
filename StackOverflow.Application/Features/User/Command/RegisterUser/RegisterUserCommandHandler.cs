

using ErrorOr;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Auth;
using StackOverflow.StackOverflow.Application.Interfaces;

namespace StackOverflow.StackOverflow.Application.Features.User.Command.RegisterUser;

public class RegisterUserCommandHandler : ICommandHandler<RegisterUserCommand, ErrorOr<AuthResponse>>
{
    private readonly IUserService _userService;
    public RegisterUserCommandHandler(IUserService userService)
    {
        _userService=userService; 
    }

    public async Task<ErrorOr<AuthResponse>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var dto= new RegisterDto
        (
            request.FirstName,
            request.LastName,
            request.UserName,
            request.Email,
            request.Password
        );

        var result=await _userService.RegisterUserAsync(dto); 

        return result;
    }
}