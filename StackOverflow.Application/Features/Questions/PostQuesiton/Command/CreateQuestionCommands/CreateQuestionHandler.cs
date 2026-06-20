using StackOverflow.StackOverflow.Application.Features.Questions.PostQuestion.Command.CreateQuestionCommand;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;
using StackOverflow.StackOverflow.Application.DTOs.Question;
using StackOverflow.StackOverflow.Application.Interfaces;
using StackOverflow.StackOverflow.Domain.Entities;
using ErrorOr;

namespace StackOverflow.StackOverflow.Application.Features.PostQuestion.Command.CreateQuestionCommands;

public class CreateQuestionCommandHandler : ICommandHandler<CreateQuestionCommand, ErrorOr<PostQuestionDto>>
{
    private readonly IRepository<Question> _repository;
    private readonly IRepository<Tag> _tagRepository;
    private readonly ICacheService _cacheService;

    public CreateQuestionCommandHandler(IRepository<Question> repository, IRepository<Tag> tagRepository, ICacheService cacheService)
    {
        _repository = repository;
        _tagRepository = tagRepository;
        _cacheService = cacheService;
    }

    public async Task<ErrorOr<PostQuestionDto>> Handle(CreateQuestionCommand request, CancellationToken cancellationToken)
    {
        var questionTags = new List<QuestionTag>();

        foreach (var tagName in request.TagsNames)
        {
            var existingTag = await _tagRepository.GetByConditionAsync(t => t.TagName == tagName);

            var tag = existingTag ?? new Tag
            {
                Id = Guid.CreateVersion7(),
                TagName = tagName
            };

            questionTags.Add(new QuestionTag { Tag = tag });
        }

        var question = new Question
        {
            Id = Guid.CreateVersion7(),
            UserProfileId = request.UserProfileId,
            Title = request.Title,
            Description = request.Description,
            QuestionTags = questionTags,
            CreatedAt = DateTime.UtcNow
        };
        var tagNames = questionTags.Select(qt => qt.Tag.TagName).ToList();


        await _repository.CreateAsync(question);
        await _repository.SaveChangesAsync();
        await _cacheService.RemoveAsync("questions:list:page1");

        return new PostQuestionDto(
            question.Title,
            question.Description,
            tagNames
        );
    }
}