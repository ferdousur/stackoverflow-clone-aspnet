
using StackOverflow.StackOverflow.Application.Features.Answers.AnswerVotes.Command.AnswerUpVote;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace StackOverflow.StackOverflow.Host.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnswerDownVoteController : ControllerBase
{
    private readonly IMediator _mediator;
    public AnswerDownVoteController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPatch("{answerId}")]
    public async Task<IActionResult> AnswerDownVoteAsync(Guid answerId)
    {
        var userProfileId = Guid.Parse(User.FindFirst("UserProfileId")!.Value);
        var command = new AnswerDownVoteCommand(
            userProfileId, answerId
         );
        var result = await _mediator.Send(command);
        if (result.IsError)
            return BadRequest(result.Errors);
        return Ok(result.Value);
    }
}