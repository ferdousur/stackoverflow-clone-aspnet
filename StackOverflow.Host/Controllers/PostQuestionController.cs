using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackOverflow.StackOverflow.Application.DTOs.Question;
using StackOverflow.StackOverflow.Application.Features.Questions.PostQuestion.Command.CreateQuestionCommand;

namespace StackOverflow.StackOverflow.Host.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PostQuesitonController : ControllerBase
{
    private readonly IMediator _mediator;
    public PostQuesitonController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> PostQuestionAsync([FromBody] PostQuestionDto dto)
    {
        var userProfileId = Guid.Parse(User.FindFirst("UserProfileId")!.Value);
        var command = new CreateQuestionCommand
        (
            dto.Title,
            dto.Description,
            userProfileId,
            dto.TagsNames
        );

        var result = await _mediator.Send(command);
        if (result.IsError)
        {
            return BadRequest(result.Errors);
        }
        return Ok(result.Value);
    }
}