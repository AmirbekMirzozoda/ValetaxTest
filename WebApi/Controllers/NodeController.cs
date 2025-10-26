using System.ComponentModel.DataAnnotations;
using Application.Nodes.NodeCreate;
using Application.Nodes.NodeDelete;
using Application.Nodes.NodeRename;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Authorize]
[ApiController]
public class NodeController(IMediator mediator) : ControllerBase
{
    [HttpPost("/api.user.tree.node.create")]
    public async Task<IActionResult> Create([FromQuery] [Required] string treeName, [FromQuery] long? parentNodeId,
        [FromQuery] [Required] string nodeName)
    {
        await mediator.Send(new NodeCreateCommand(treeName, parentNodeId, nodeName));
        return Ok();
    }

    [HttpPost("/api.user.tree.node.delete")]
    public async Task<IActionResult> Delete([FromQuery] [Required] long nodeId)
    {
        await mediator.Send(new NodeDeleteCommand(nodeId));
        return Ok();
    }
    
    [HttpPost("/api.user.tree.node.rename")]
    public async Task<IActionResult> Rename([FromQuery] [Required] long nodeId, [FromQuery] [Required] string newNodeName)
    {
        await mediator.Send(new NodeRenameCommand(nodeId, newNodeName));
        return Ok();
    }
}