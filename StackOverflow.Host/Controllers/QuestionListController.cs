using MediatR;
using Microsoft.AspNetCore.Mvc;
using StackOverflow.StackOverflow.Application.Features.Questions.Query.PostQuestion;

namespace StackOverflow.StackOverflow.Host.Controller;

[ApiController]
[Route("api/[controller]")]
public class QuestionListController : ControllerBase
{
    private readonly IMediator _mediator;
    public QuestionListController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetQuestionListAsync([FromQuery] GetQuestionQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }
    [HttpGet("details/{id:guid}")]
    public async Task<IActionResult> GetQuestionDetailsAsync(Guid id)
    {
        var query = new GetQuestionDetailQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}