using ErrorOr;
using StackOverflow.StackOverflow.Application.CommonForPagination;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Question;

namespace StackOverflow.StackOverflow.Application.Features.Questions.Query.PostQuestion;

public record GetQuestionQuery(
    int PageNumber,
    int PageSize,
    string? TagName
) : IQuery<ErrorOr<PagedResult<QuestionListDto>>>;