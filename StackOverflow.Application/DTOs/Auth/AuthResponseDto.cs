
namespace StackOverflow.StackOverflow.Application.DTOs.Auth;

public record class AuthResponse(string UserName, string role, string token, DateTime TokenExpiresAt);