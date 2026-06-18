
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackOverflow.StackOverflow.Application.DTOs.Answer;
using StackOverflow.StackOverflow.Application.Features.Answers.PostAnswer.Command;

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
    public async Task<IActionResult> AnswerQuestionAsync(Guid questionId, [FromBody] PostAnswerDto dto)
    {
        var userProfileId = Guid.Parse(User.FindFirst("UserProfileId")!.Value);
        var command = new CreateAnswerCommand(
             dto.AnswerContent,
             questionId,
             userProfileId
         );
        var result = await _mediator.Send(command);
        if (result.IsError)
            return BadRequest(result.Errors);

        return Ok(result.Value);
    }
}