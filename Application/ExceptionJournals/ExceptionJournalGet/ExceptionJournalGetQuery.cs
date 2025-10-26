using MediatR;

namespace Application.ExceptionJournals.ExceptionJournalGet;

public record ExceptionJournalGetQuery(long Id) : IRequest<ExceptionJournalDto>;