using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackOverflow.StackOverflow.Application.Interfaces;
using StackOverflow.StackOverflow.Infrastructure.Identity;
using StackOverflow.StackOverflow.Infrastructure.Identity.Services;
using StackOverflow.StackOverflow.Infrastructure.Persistence.Data.DbContext;
using StackOverflow.StackOverflow.Infrastructure.Persistence.Repository;

namespace StackOverflow.StackOverflow.Infrastructure;

public static class DependencyInjections
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IUserService, UserService>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IQuestionRepository, QuestionRepository>();


        return services;
    }
}