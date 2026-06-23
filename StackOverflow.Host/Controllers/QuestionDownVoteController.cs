
using StackOverflow.StackOverflow.Application.Features.Questions.QuestionVotes.Command;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace StackOverflow.StackOverflow.Host.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class QuestionDownVoteController : ControllerBase
{
    private readonly IMediator _mediator;
    public QuestionDownVoteController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPatch("{questionId}")]
    public async Task<IActionResult> QuestionDownVoteAsync(Guid questionId)
    {
        var userProfileId = Guid.Parse(User.FindFirst("UserProfileId")!.Value);
        var command = new QuestionDownVoteCommand(
            userProfileId, questionId
         );
        var result = await _mediator.Send(command);
        if (result.IsError)
            return BadRequest(result.Errors);
        return Ok(result.Value);
    }
}