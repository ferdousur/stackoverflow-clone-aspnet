using MediatR;
using StackOverflow.StackOverflow.Application.CommonForPagination;
using StackOverflow.StackOverflow.Application.Interfaces;
using StackOverflow.StackOverflow.Domain.Entities;

namespace StackOverflow.Host.Questions.PostQuestion.Query.GetQuestionsList;

public class GetQuestionsListHandler : IRequestHandler<GetQuestionsListQuery, PagedResult<QuestionListDto>>
{
    private readonly IRepository<Question> _questions;
    public GetQuestionsListHandler(IRepository<Question> questions)
    {
        _questions = questions;
    }

    public async Task<PagedResult<QuestionListDto>> Handle(GetQuestionsListQuery request, CancellationToken cancellationToken)
    {
        var paginationParams = new PaginationParams
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };

        var pagedQuestions = await _questions.GetAllAsync(paginationParams);

        var dtoList = pagedQuestions.Items.Select(q => new QuestionListDto
        {
            Title = q.Title,
            AnswerShortDescription = q.Description.Length > 150
                ? q.Description.Substring(0, 150) + "..."
                : q.Description,
            AnswerCount = q.Answers?.Count ?? 0,
            Tags = q.QuestionTags?.Select(qt => qt.Tag.TagName).ToList() ?? new List<string>()
        }).ToList();

        return new PagedResult<QuestionListDto>
        {
            Items = dtoList,
            TotalItem = pagedQuestions.TotalItem,
            PageNumber = pagedQuestions.PageNumber,
            PageSize = pagedQuestions.PageSize
        };
    }
}
