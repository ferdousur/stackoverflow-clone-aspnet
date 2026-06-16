
using Microsoft.Extensions.DependencyInjection;
using StackOverflow.StackOverflow.Application.Interfaces;

namespace StackOverflow.StackOverflow.Application; 

public static class DependencyInjections
{
   public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => 
            cfg.RegisterServicesFromAssembly(typeof(IUserService).Assembly));
        
        return services;
    }
}