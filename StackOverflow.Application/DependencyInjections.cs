using StackOverflow.StackOverflow.Application.Features.Questions.PostQuestion.Command.CreateQuestionCommand;
using StackOverflow.StackOverflow.Application.Features.Answers.AcceptedAnswer.Command;
using StackOverflow.StackOverflow.Application.Features.Answers.PostAnswer.Command;
using StackOverflow.StackOverflow.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using StackOverflow.StackOverflow.Application.Features.Answers.AnswerVotes.Command;
using StackOverflow.StackOverflow.Application.Features.Answers.AnswerVotes.Command.AnswerUpVote;
using StackOverflow.StackOverflow.Application.Features.Questions.QuestionVotes.Command;
using StackOverflow.StackOverflow.Application.Features.Questions.Query.PostQuestion;
using StackOverflow.StackOverflow.Application.Cores.Behaviors;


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
            cfg.RegisterServicesFromAssembly(typeof(ToggleAnswerAcceptanceCommand).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(AnswerUpVoteCommand).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(AnswerDownVoteCommand).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(QuestionUpVoteCommand).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(QuestionDownVoteCommand).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(GetQuestionQuery).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(GetQuestionDetailQuery).Assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        return services;
    }
}