using StackOverflow.StackOverflow.Application.DTOs.Auth;

namespace StackOverflow.StackOverflow.Application.Interfaces;


public interface IUserService
{
    Task<AuthResponse> RegisterUserAsync(RegisterDto dto);
    Task<AuthResponse> LoginAsync(LoginDto dto);
    
}