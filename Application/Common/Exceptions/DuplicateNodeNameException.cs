namespace Application.Common.Exceptions;

public class DuplicateNodeNameException(string message) : SecureException(message);