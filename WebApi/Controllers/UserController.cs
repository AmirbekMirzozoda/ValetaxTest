using System.ComponentModel.DataAnnotations;
using Application.Users.RememberMe;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
public class UserController(IMediator mediator) : ControllerBase
{
    [HttpPost("/api.user.partner.rememberMe")]
    public async Task<IActionResult> RememberMe([FromQuery] [Required]string code)
    {
        var result = await mediator.Send(new RememberMeCommand(code));
        return Ok(result);
    }
}