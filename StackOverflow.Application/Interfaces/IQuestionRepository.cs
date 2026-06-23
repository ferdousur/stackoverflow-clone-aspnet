
using StackOverflow.StackOverflow.Application.CommonForPagination;
using StackOverflow.StackOverflow.Application.DTOs.Question;

namespace StackOverflow.StackOverflow.Application.Interfaces;

public interface IQuestionRepository
{
    Task<PagedResult<QuestionListDto>> GetQuestionListAsync(PaginationParams paginationParams, string? tagName);
    Task<QuestionDetailDto?> GetQuestionDetailsAsync(Guid questionId);
}