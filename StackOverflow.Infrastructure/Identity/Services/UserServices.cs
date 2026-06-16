using StackOverflow.StackOverflow.Infrastructure.Persistence.Data.DbContext;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text;
using StackOverflow.StackOverflow.Application.DTOs.Auth;
using StackOverflow.StackOverflow.Domain.Entities;
using StackOverflow.StackOverflow.Application.Constants;
using StackOverflow.StackOverflow.Application.Interfaces;

namespace StackOverflow.StackOverflow.Infrastructure.Identity.Services;

public class UserService : IUserService
{
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signinManager;

    public UserService(ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signinManager,
        IConfiguration configuration)
    {
        _context = context;
        _userManager = userManager;
        _signinManager = signinManager;
        _configuration = configuration;
    }

    // string FirstName, string LastName, string UserName, string Email, string Password
    public async Task<AuthResponse> RegisterUserAsync(RegisterDto dto)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var user = new ApplicationUser
            {
                Id = Guid.CreateVersion7(),
                Email = dto.Email,
                UserName = dto.Email,
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                throw new Exception(string.Join(",", result.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(user, Roles.User);

            var userProfile = new UserProfile
            {
                Id = Guid.CreateVersion7(),
                ApplicationUserId = user.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                ReputationScore = 0
            };

            await _context.UserProfiles.AddAsync(userProfile);
            await _context.SaveChangesAsync();

            var token = await GenerateJWTToken(user, Roles.User);

            await transaction.CommitAsync();

            return new AuthResponse(
                user.UserName!,
                user.Email!,
                token,
                DateTime.UtcNow.AddHours(1)
            );
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<AuthResponse> LoginAsync(LoginDto dto)
    {
        var result= await _userManager.FindByEmailAsync(dto.UserName);
        if(result is null)
        {
            throw new Exception("User Not Found"); 
        }
        var isAuthenticate=  await _signinManager.CheckPasswordSignInAsync(result, dto.Password, false);
        if(!isAuthenticate.Succeeded)
        {
            throw new Exception("Invalid Credentials"); 
        }
        var roles= await _userManager.GetRolesAsync(result);
        var role=roles.FirstOrDefault()!;
        var token= await GenerateJWTToken(result, role);
  
        return new AuthResponse
        (
            result.UserName!, Roles.User, token, DateTime.UtcNow.AddHours(1)
        );
    }

    protected async Task<string> GenerateJWTToken(ApplicationUser user, string role)
    {
        var key = _configuration["JwtSettings:SecretKey"];
        var byteKey = Encoding.UTF8.GetBytes(key!);
        var SecurityKey = new SymmetricSecurityKey(byteKey);
        var Cred = new SigningCredentials(SecurityKey, SecurityAlgorithms.HmacSha256);
        var UserProfileId = await _context.UserProfiles.FirstOrDefaultAsync(id => id.ApplicationUserId == user.Id);
        var claims = new Claim[]
        {
            new ("UserId", user.Id.ToString()),
            new (ClaimTypes.Email, user.Email!),
            new (ClaimTypes.Role, role ),
            new ("UserProfileId", UserProfileId!.Id.ToString()!)
        };
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            SigningCredentials = Cred,
            Expires = DateTime.UtcNow.AddHours(1)
        };
        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(descriptor);
        return handler.WriteToken(token);
    }
}
