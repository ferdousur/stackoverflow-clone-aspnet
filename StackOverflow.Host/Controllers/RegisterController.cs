using MediatR;
using Microsoft.AspNetCore.Mvc;
using StackOverflow.StackOverflow.Application.Features.User.Command.RegisterUser;

namespace StackOverflow.StackOverflow.Host.Controller;

[ApiController]
[Route("api/[controller]")]
public class RegisterController : ControllerBase
{
    private readonly IMediator _mediator;
    public RegisterController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> RegisterAsync([FromBody] RegisterUserCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsError)
        {
            return BadRequest(result.Errors);
        }

        return Ok(result.Value);
    }
}