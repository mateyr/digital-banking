using Domain.Errors;

namespace Domain.Accounts;

public sealed class Account
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public required string AccountNumber { get; set; }
    public decimal Balance { get; set; }

    public Transaction Deposit(decimal amount)
    {
        Balance += amount;

        return CreateTransaction(TransactionType.Deposit, amount);
    }

    public Transaction Withdraw(decimal amount)
    {
        if (amount > Balance)
        {
            throw new InsufficientFundsException();
        }

        Balance -= amount;

        return CreateTransaction(TransactionType.Withdrawal, amount);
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
