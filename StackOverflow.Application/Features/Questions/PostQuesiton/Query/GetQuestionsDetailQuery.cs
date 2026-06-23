using ErrorOr;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Question;

namespace StackOverflow.StackOverflow.Application.Features.Questions.Query.PostQuestion;

public record GetQuestionDetailQuery(
    Guid Id
) : IQuery<ErrorOr<QuestionDetailDto?>>;