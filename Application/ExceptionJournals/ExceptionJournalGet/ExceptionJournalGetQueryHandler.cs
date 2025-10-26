using Application.Common.Exceptions;
using AutoMapper;
using Domain.Repositories;
using MediatR;

namespace Application.ExceptionJournals.ExceptionJournalGet;

public class ExceptionJournalGetQueryHandler(IExceptionJournalRepository repository, IMapper mapper)
    : IRequestHandler<ExceptionJournalGetQuery, ExceptionJournalDto>
{
    public async Task<ExceptionJournalDto> Handle(ExceptionJournalGetQuery request, CancellationToken cancellationToken)
    {
        var journal = await repository.GetByIdAsync(request.Id, cancellationToken);

        if (journal is null)
        {
            throw new ExceptionJournalNotFoundException($"Exception journal with Id {request.Id} not found.");
        }

        return mapper.Map<ExceptionJournalDto>(journal);
    }
}