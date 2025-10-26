using Application.Common.Extensions;
using Application.ExceptionJournals.ExceptionJournalGetRange.Models;
using Domain.Common.AbstractClasses;
using Domain.Entities;

namespace Application.ExceptionJournals.ExceptionJournalGetRange;

public class ExceptionJournalSpec : EntitySpecBase<ExceptionJournal, ExceptionJournalGetRangeFilter>
{
    public override void HandleFilter(ExceptionJournalGetRangeFilter f)
    {
        Query.WhereNext(f.Type, x => x.Type == f.Type)
            .WhereNext(f.ResponseStatus, x => x.ResponseStatus == f.ResponseStatus)
            .WhereNext(f.EventId, x => x.EventId == f.EventId)
            .WhereNext(f.RequestPath, x => x.RequestPath == f.RequestPath)
            .WhereNext(f.FromCreatedAt, x => x.CreatedAt >= f.FromCreatedAt)
            .WhereNext(f.ToCreatedAt, x => x.CreatedAt <= f.ToCreatedAt);
    }
}