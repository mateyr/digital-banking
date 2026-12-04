namespace Domain.Errors;

public abstract class BusinessException(string message) : Exception(message);

public sealed class NotFoundException(string message) : BusinessException(message);
