namespace CleanTemplate.Application.Common;

public class NotFoundException(string name, Guid id) : Exception($"{name} {id} was not found.");

public class ConflictException(string message) : Exception(message);
