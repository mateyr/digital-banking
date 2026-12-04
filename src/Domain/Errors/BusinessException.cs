namespace Domain.Errors;

public abstract class BusinessException(string message) : Exception(message);

public sealed class NotFoundException(string message) : BusinessException(message);

public sealed class AccountLimitReachedException() : BusinessException("No more accounts can be created today.");

public sealed class InvalidAmountException(string message) : BusinessException(message);

public sealed class InsufficientFundsException() : BusinessException("The account has insufficient funds.");
