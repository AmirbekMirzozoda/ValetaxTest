namespace Application.Common.Exceptions;

public class NodeNotFoundException(string message) : SecureException(message);