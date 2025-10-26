using Application.Common.Extensions;
using AutoMapper;
using Domain.Common.Models;
using Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.ExceptionJournals.ExceptionJournalGetRange;

public class ExceptionJournalGetRangeQueryHandler(
    ExceptionJournalSpec spec,
    IExceptionJournalRepository repository,
    IMapper mapper)
    : IRequestHandler<ExceptionJournalGetRangeQuery, PagingModel<ExceptionJournalDto>>
{
    public async Task<PagingModel<ExceptionJournalDto>> Handle(ExceptionJournalGetRangeQuery request,
        CancellationToken cancellationToken)
    {
        var specResult = spec.GetFor(request.Filter);

        var q = repository
            .Queryable(specResult)
            .AsNoTracking();

        var journals = await q
            .Skip(request.Skip)
            .Take(request.Take)
            .ToListAsync(cancellationToken);

        var paged = new PagingModel<ExceptionJournalDto>
        {
            Skip = request.Skip,
            Take = request.Take,
            TotalItems = await q.CountAsync(cancellationToken),
            Items = mapper.Map<List<ExceptionJournalDto>>(journals)
        };

        return paged;
    }
}