using Domain.Errors;

namespace Domain.Accounts;

public sealed class Account
{
    public const decimal MaxAmount = 1_000_000;

    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public required string AccountNumber { get; set; }
    public decimal Balance { get; set; }

    public Transaction Deposit(decimal amount)
    {
        ValidateAmount(amount);

        Balance += amount;

        return CreateTransaction(TransactionType.Deposit, amount);
    }

    public Transaction Withdraw(decimal amount)
    {
        ValidateAmount(amount);

        if (amount > Balance)
        {
            throw new InsufficientFundsException();
        }

        Balance -= amount;

        return CreateTransaction(TransactionType.Withdrawal, amount);
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
        {
            throw new InvalidAmountException("The amount must be greater than zero.");
        }

        if (amount > MaxAmount)
        {
            throw new InvalidAmountException($"The amount cannot exceed {MaxAmount}.");
        }

        if (decimal.Round(amount, 2) != amount)
        {
            throw new InvalidAmountException("The amount cannot have more than two decimal places.");
        }
    }

    private Transaction CreateTransaction(TransactionType type, decimal amount) => new()
    {
        Id = Guid.CreateVersion7(),
        AccountId = Id,
        Type = type,
        Amount = amount,
        BalanceAfter = Balance,
        CreatedAt = DateTime.UtcNow
    };
}
