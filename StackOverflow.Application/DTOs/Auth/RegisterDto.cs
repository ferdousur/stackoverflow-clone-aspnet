
namespace StackOverflow.StackOverflow.Application.DTOs.Auth;

public record class RegisterDto(string FirstName, string LastName, string UserName, string Email, string Password);