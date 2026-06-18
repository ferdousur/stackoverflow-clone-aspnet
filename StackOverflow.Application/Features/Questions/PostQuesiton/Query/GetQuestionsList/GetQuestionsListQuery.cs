using MediatR;
using StackOverflow.StackOverflow.Application.CommonForPagination;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;

namespace StackOverflow.Host.Questions.PostQuestion.Query.GetQuestionsList;

public record GetQuestionsListQuery(
    int PageNumber = 1,
    int PageSize = 10) : IQuery<PagedResult<QuestionListDto>>;
