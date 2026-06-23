using StackOverflow.StackOverflow.Infrastructure.Persistence.Data.DbContext;
using StackOverflow.StackOverflow.Application.CommonForPagination;
using StackOverflow.StackOverflow.Application.DTOs.Question;
using StackOverflow.StackOverflow.Infrastructure.Extexsion;
using StackOverflow.StackOverflow.Application.Interfaces;
using StackOverflow.StackOverflow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class QuestionRepository : IQuestionRepository
{
    private readonly ApplicationDbContext _context;
    public QuestionRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<PagedResult<QuestionListDto>> GetQuestionListAsync(PaginationParams paginationParams, string? tagName)
    {
        IQueryable<Question> query = _context.Questions.AsNoTracking();

        //filter by tag
        if (!string.IsNullOrEmpty(tagName))
            query = query.Where(q => q.QuestionTags.Any(qt => qt.Tag.TagName == tagName))
                    .OrderByDescending(x => x.CreatedAt);

        var dtoQuery = query.Select(q => new QuestionListDto(
            q.Id,
            q.Title,
            q.Description.Length > 100
                ? q.Description.Substring(0, 100) + "..."
                : q.Description,
            q.UserProfile.FirstName + " " + q.UserProfile.LastName,
            q.Answers.Count,
            q.QuestionVotes.Count(v => v.UpVote) - q.QuestionVotes.Count(v => v.DownVote),
            q.QuestionTags.Select(qt => qt.Tag.TagName).ToList(),
            q.CreatedAt,
            0
        ));

        return await dtoQuery.ToPagedResultAsync(paginationParams.PageNumber, paginationParams.PageSize);
    }


    public async Task<QuestionDetailDto?> GetQuestionDetailsAsync(Guid questionId)
    {
        IQueryable<Question> query = _context.Questions
                                    .AsNoTracking()
                                    .Where(q => q.Id == questionId)
                                    .OrderByDescending(x => x.CreatedAt);
        var dtoQuery = query.Select(q => new QuestionDetailDto(
            q.Id,
            q.Title,
             q.Description.Length > 100
                ? q.Description
                : q.Description,
            q.UserProfile.FirstName + " " + q.UserProfile.LastName,
            q.QuestionVotes.Count(v => v.UpVote) - q.QuestionVotes.Count(v => v.DownVote),
            q.QuestionTags.Select(qt => qt.Tag.TagName).ToList(),
            q.CreatedAt,
            q.Answers.Select(a => new AnswerDto
            (
                a.Id,
                    a.AnswerContent,
                    a.UserProfile.FirstName + " " + a.UserProfile.LastName,
                    a.IsAccepted,
                    a.AnswerVotes.Count(v => v.UpVote) - a.AnswerVotes.Count(v => v.DownVote),
                    a.CreatedAt
                )).ToList(),
                0
        ));

        return await dtoQuery.FirstOrDefaultAsync();
    }
}