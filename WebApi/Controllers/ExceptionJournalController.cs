using System.ComponentModel.DataAnnotations;
using Application.ExceptionJournals.ExceptionJournalGet;
using Application.ExceptionJournals.ExceptionJournalGetRange;
using Application.ExceptionJournals.ExceptionJournalGetRange.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Authorize]
[ApiController]
public class ExceptionJournalController(IMediator mediator) : ControllerBase
{
    [HttpPost("/api.user.journal.getRange")]
    public async Task<IActionResult> GetRange([FromQuery] [Required] int skip, [FromQuery] [Required] int take, 
        [FromBody] ExceptionJournalGetRangeFilter filter)
    {
        var journals = await mediator.Send(new ExceptionJournalGetRangeQuery
        {
            Skip = skip,
            Take = take,
            Filter = filter
        });
        
        return Ok(journals);
    }
    
    
    [HttpPost("/api.user.journal.getSingle")]
    public async Task<IActionResult> GetSingle([FromQuery] [Required] long id)
    {
        var journal = await mediator.Send(new ExceptionJournalGetQuery(id));
        return Ok(journal);
    }
}