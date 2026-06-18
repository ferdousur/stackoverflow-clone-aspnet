using MediatR;
using StackOverflow.StackOverflow.Application.Interfaces;
using StackOverflow.StackOverflow.Domain.Entities;

namespace StackOverflow.Host.Questions.PostQuestion.Query.GetQuestionDetails;

public class GetQuestionDetailsHandler : IRequestHandler<GetQuestionDetailsQuery, QuestionDetailsDto?>
{
    private readonly IRepository<Question> _questions;


    public GetQuestionDetailsHandler(IRepository<Question> questions)
    {
        _questions = questions;
    }

    public Task<QuestionDetailsDto?> Handle(GetQuestionDetailsQuery request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}