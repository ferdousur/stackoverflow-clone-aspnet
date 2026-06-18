using MediatR;
using StackOverflow.StackOverflow.Application.Cores.Abstractions;

namespace StackOverflow.Host.Questions.PostQuestion.Query.GetQuestionDetails;

public record GetQuestionDetailsQuery(Guid QuestionId) : IQuery<QuestionDetailsDto?>;