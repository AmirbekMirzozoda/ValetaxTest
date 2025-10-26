using System.ComponentModel.DataAnnotations;
using Application.Trees.TreeGet;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Authorize]
[ApiController]
public class TreeController(IMediator mediator) : ControllerBase
{
    [HttpPost("/api.user.tree.get")]
    public async Task<IActionResult> GetTree([FromQuery] [Required] string treeName)
    {
        var tree = await mediator.Send(new TreeGetQuery(treeName));
        return Ok(tree);
    }
}