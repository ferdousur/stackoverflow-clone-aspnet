
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackOverflow.StackOverflow.Application.Features.Answers.PostAnswer.Command.CreateAnswerCommands;

namespace StackOverflow.StackOverflow.Host.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnswerQuestionController : ControllerBase
{
    private readonly IMediator _mediator;
    public AnswerQuestionController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPost("{questionId}")]
    public async Task<IActionResult> AnswerQuestionAsync(Guid questionId, [FromBody] CreateAnswerCommand command)
    {
        var userProfileId = Guid.Parse(User.FindFirst("UserProfileId")!.Value);
        var commandWithUser = command with
        {
            UserProfileId = userProfileId,
            QuestionId = questionId
        };
        var result = await _mediator.Send(commandWithUser);
        if (result.IsError)
            return BadRequest(result.Errors);

        return Ok(result.Value);
    }
}