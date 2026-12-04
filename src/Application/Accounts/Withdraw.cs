using Application.Abstractions.Data;
using Application.Abstractions.Messaging;

using Domain.Accounts;
using Domain.Errors;

using Microsoft.EntityFrameworkCore;

namespace Application.Accounts;

public sealed record WithdrawCommand(string AccountNumber, decimal Amount) : ICommand<WithdrawResponse>;

public sealed record WithdrawResponse(Guid TransactionId, decimal Balance);

internal sealed class WithdrawHandler(IApplicationDbContext context)
    : ICommandHandler<WithdrawCommand, WithdrawResponse>
{
    public async Task<WithdrawResponse> Handle(WithdrawCommand command, CancellationToken cancellationToken)
    {
        Account account = await context.Accounts
            .SingleOrDefaultAsync(a => a.AccountNumber == command.AccountNumber, cancellationToken)
            ?? throw new NotFoundException("The account was not found.");

        Transaction transaction = account.Withdraw(command.Amount);

        context.Transactions.Add(transaction);

        await context.SaveChangesAsync(cancellationToken);

        return new WithdrawResponse(transaction.Id, transaction.BalanceAfter);
    }
}
