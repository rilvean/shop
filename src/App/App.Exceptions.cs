namespace App.Exceptions;

public class AuthorizationException(string message) : Exception(message) { }
public class AccessDeniedException(string message) : Exception(message) { }
public class NotFoundException(string message) : Exception(message) { }