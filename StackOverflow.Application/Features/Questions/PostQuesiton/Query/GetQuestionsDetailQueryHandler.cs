using StackOverflow.StackOverflow.Application.CommonForPagination;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Question;
using StackOverflow.StackOverflow.Application.Interfaces;

namespace StackOverflow.StackOverflow.Application.Features.Questions.Query.PostQuestion;

public class GetQuestionsDetailQueryHandler : IQueryHandler<GetQuestionDetailQuery, QuestionDetailDto?>
{
    private IQuestionRepository _questionRepository;
    public GetQuestionsDetailQueryHandler(IQuestionRepository questionRepository)
    {
        _questionRepository = questionRepository;
    }

    public async Task<QuestionDetailDto?> Handle(GetQuestionDetailQuery request, CancellationToken cancellationToken)
    {
        var questionDetail = await _questionRepository.GetQuestionDetailsAsync(request.Id);

        return questionDetail!;
    }
}