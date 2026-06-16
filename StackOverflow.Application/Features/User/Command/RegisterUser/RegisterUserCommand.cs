using ErrorOr;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Auth;

namespace StackOverflow.StackOverflow.Application.Features.User.Command.RegisterUser;

public record RegisterUserCommand (
    string FirstName, 
    string LastName, 
    string UserName, 
    string Email, 
    string Password) : ICommand<ErrorOr<AuthResponse>>;
