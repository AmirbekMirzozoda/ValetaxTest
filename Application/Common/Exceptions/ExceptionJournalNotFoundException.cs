namespace Application.Common.Exceptions;

public class ExceptionJournalNotFoundException(string message) : SecureException(message);