

using StackOverflow.StackOverflow.Application.CommonForPagination;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Question;
using StackOverflow.StackOverflow.Application.Interfaces;

namespace StackOverflow.StackOverflow.Application.Features.Questions.Query.PostQuestion;

public class GetQuestionsQueryHandler : IQueryHandler<GetQuestionQuery, PagedResult<QuestionListDto>>
{
    private IQuestionRepository _questionRepository;
    public GetQuestionsQueryHandler(IQuestionRepository questionRepository)
    {
        _questionRepository = questionRepository;
    }

    public async Task<PagedResult<QuestionListDto>> Handle(GetQuestionQuery request,
                            CancellationToken cancellationToken)
    {
        var paginationParams = new PaginationParams
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
        var questionList = await _questionRepository.GetQuestionListAsync(
            paginationParams,
            request.TagName);


        return questionList;
    }
}