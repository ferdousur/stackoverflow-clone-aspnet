
using Microsoft.Extensions.DependencyInjection;
using StackOverflow.StackOverflow.Application.Features.Answers.PostAnswer.Command.CreateAnswerCommands;
using StackOverflow.StackOverflow.Application.Features.Questions.PostQuestion.Command.CreateQuestionCommand;
using StackOverflow.StackOverflow.Application.Interfaces;

namespace StackOverflow.StackOverflow.Application;

public static class DependencyInjections
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(IUserService).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(CreateQuestionCommand).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(CreateAnswerCommand).Assembly);

        });


        return services;
    }
}