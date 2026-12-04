using Domain.Accounts;
using Domain.Errors;

namespace UnitTests;

public class AccountTests
{
    private readonly Account _account = new()
    {
        Id = Guid.CreateVersion7(),
        AccountNumber = "ACC-20260101-0001",
        Balance = 100
    };

    [Fact]
    public void Deposit_IncreasesBalance()
    {
        Transaction transaction = _account.Deposit(50);

        Assert.Equal(150, _account.Balance);
        Assert.Equal(TransactionType.Deposit, transaction.Type);
        Assert.Equal(50, transaction.Amount);
        Assert.Equal(150, transaction.BalanceAfter);
    }

    [Fact]
    public void Withdraw_WithSufficientFunds_DecreasesBalance()
    {
        Transaction transaction = _account.Withdraw(30);

        Assert.Equal(70, _account.Balance);
        Assert.Equal(TransactionType.Withdrawal, transaction.Type);
        Assert.Equal(30, transaction.Amount);
        Assert.Equal(70, transaction.BalanceAfter);
    }

    [Fact]
    public void Withdraw_EntireBalance_LeavesBalanceAtZero()
    {
        _account.Withdraw(100);

        Assert.Equal(0, _account.Balance);
    }

    [Fact]
    public void Withdraw_WithInsufficientFunds_ThrowsAndKeepsBalance()
    {
        Assert.Throws<InsufficientFundsException>(() => _account.Withdraw(100.01m));

        Assert.Equal(100, _account.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-500)]
    public void DepositAndWithdraw_WithZeroOrNegativeAmount_ThrowAndKeepBalance(int amount)
    {
        Assert.Throws<InvalidAmountException>(() => _account.Deposit(amount));
        Assert.Throws<InvalidAmountException>(() => _account.Withdraw(amount));

        Assert.Equal(100, _account.Balance);
    }

    [Fact]
    public void Deposit_AboveMaxAmount_ThrowsAndKeepsBalance()
    {
        Assert.Throws<InvalidAmountException>(() => _account.Deposit(Account.MaxAmount + 1));

        Assert.Equal(100, _account.Balance);
    }

    [Fact]
    public void DepositAndWithdraw_WithMoreThanTwoDecimals_ThrowAndKeepBalance()
    {
        Assert.Throws<InvalidAmountException>(() => _account.Deposit(0.015m));
        Assert.Throws<InvalidAmountException>(() => _account.Withdraw(0.015m));

        Assert.Equal(100, _account.Balance);
    }
}
