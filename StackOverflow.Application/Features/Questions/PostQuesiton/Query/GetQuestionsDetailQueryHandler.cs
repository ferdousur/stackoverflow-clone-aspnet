using ErrorOr;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Question;
using StackOverflow.StackOverflow.Application.Interfaces;

namespace StackOverflow.StackOverflow.Application.Features.Questions.Query.PostQuestion;

public class GetQuestionsDetailQueryHandler : IQueryHandler<GetQuestionDetailQuery, ErrorOr<QuestionDetailDto?>>
{
    private readonly IQuestionRepository _questionRepository;
    private readonly ICacheService _cacheService;
    public GetQuestionsDetailQueryHandler(IQuestionRepository questionRepository, ICacheService cacheService)
    {
        _questionRepository = questionRepository;
        _cacheService = cacheService;
    }

    public async Task<ErrorOr<QuestionDetailDto?>> Handle(GetQuestionDetailQuery request, CancellationToken cancellationToken)
    {
        var questionDetail = await _questionRepository.GetQuestionDetailsAsync(request.Id);

        if (questionDetail == null)
            return Error.NotFound("Question.NotFound", "Question not found!");

        // View count increment - Redis e
        var viewKey = $"question:views:{request.Id}";
        await _cacheService.IncrementAsync(viewKey);
        var viewCount = await _cacheService.IncrementAsync(viewKey);
        var result = questionDetail with { ViewCount = (int)viewCount };
        return result;
    }
}