namespace Domain.Exceptions;

public class DomainRuleException(string message) : Exception(message) { }
public class NotFoundException(string message) : Exception(message) { }