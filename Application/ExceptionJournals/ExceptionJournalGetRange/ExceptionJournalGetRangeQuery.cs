using Application.ExceptionJournals.ExceptionJournalGetRange.Models;
using Domain.Common.Models;
using MediatR;

namespace Application.ExceptionJournals.ExceptionJournalGetRange;

public class ExceptionJournalGetRangeQuery : IRequest<PagingModel<ExceptionJournalDto>>
{
    public int Skip { get; set; }
    public int Take { get; set; }

    public ExceptionJournalGetRangeFilter? Filter { get; set; }
}