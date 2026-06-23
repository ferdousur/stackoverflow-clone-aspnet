
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackOverflow.StackOverflow.Application.Features.Answers.AnswerVotes.Command;

namespace StackOverflow.StackOverflow.Host.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnswerUpVoteController : ControllerBase
{
    private readonly IMediator _mediator;
    public AnswerUpVoteController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPatch("{answerId}")]
    public async Task<IActionResult> AnswerUpVoteAsync(Guid answerId)
    {
        var userProfileId = Guid.Parse(User.FindFirst("UserProfileId")!.Value);
        var command = new AnswerUpVoteCommand(
            userProfileId, answerId
         );
        var result = await _mediator.Send(command);
        if (result.IsError)
            return BadRequest(result.Errors);
        return Ok(result.Value);
    }
}