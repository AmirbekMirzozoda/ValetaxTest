namespace Application.Common.Exceptions;

public class TreeNotFoundException(string message) : SecureException(message);