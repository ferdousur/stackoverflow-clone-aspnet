using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackOverflow.StackOverflow.Application.Features.Answers.AcceptedAnswer.Command;

namespace StackOverflow.StackOverflow.Host.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AcceptedAnswerController : ControllerBase
{
    private readonly IMediator _mediator;
    public AcceptedAnswerController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPatch("{questionId}/accept/{answerId}")]
    public async Task<IActionResult> AcceptAnswerAsync(Guid questionId, Guid answerId)
    {
        var userProfileId = Guid.Parse(User.FindFirst("UserProfileId")!.Value);
        var command = new AnswerAcceptedCommand(
            questionId,
            answerId,
            userProfileId
         );
        var result = await _mediator.Send(command);
        if (result.IsError)
            return BadRequest(result.Errors);
        return Ok(result.Value);
    }
}