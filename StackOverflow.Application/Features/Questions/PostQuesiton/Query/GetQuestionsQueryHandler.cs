using StackOverflow.StackOverflow.Application.CommonForPagination;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Question;
using StackOverflow.StackOverflow.Application.Interfaces;
using ErrorOr;



namespace StackOverflow.StackOverflow.Application.Features.Questions.Query.PostQuestion;

public class GetQuestionsQueryHandler : IQueryHandler<GetQuestionQuery, ErrorOr<PagedResult<QuestionListDto>>>
{
    private readonly IQuestionRepository _questionRepository;
    private readonly ICacheService _cacheService;
    public GetQuestionsQueryHandler(IQuestionRepository questionRepository, ICacheService cacheService)
    {
        _questionRepository = questionRepository;
        _cacheService = cacheService;
    }

    public async Task<ErrorOr<PagedResult<QuestionListDto>>> Handle(GetQuestionQuery request, CancellationToken cancellationToken)
    {
        var paginationParams = new PaginationParams
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };

        //1st page cache
        var isCacheable = request.PageNumber == 1 && string.IsNullOrEmpty(request.TagName);
        var cacheKey = "questions:list:page1";

        if (isCacheable)
        {
            var cached = await _cacheService.GetAsync<PagedResult<QuestionListDto>>(cacheKey);
            if (cached != null)
                return cached; // Cache HIT
        }

        var questionList = await _questionRepository.GetQuestionListAsync(paginationParams, request.TagName);

        if (questionList == null)
            return Error.NotFound("Question.NotFound", "Questions not found");

        if (isCacheable)
            await _cacheService.SetAsync(cacheKey, questionList, TimeSpan.FromMinutes(5));

        return questionList;
    }
}