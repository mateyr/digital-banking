using Application.Abstractions.Data;
using Application.Abstractions.Messaging;

using Domain.Accounts;
using Domain.Errors;

using Microsoft.EntityFrameworkCore;

namespace Application.Accounts;

public sealed record DepositCommand(string AccountNumber, decimal Amount) : ICommand<DepositResponse>;

public sealed record DepositResponse(Guid TransactionId, decimal Balance);

internal sealed class DepositHandler(IApplicationDbContext context)
    : ICommandHandler<DepositCommand, DepositResponse>
{
    public async Task<DepositResponse> Handle(DepositCommand command, CancellationToken cancellationToken)
    {
        Account account = await context.Accounts
            .SingleOrDefaultAsync(a => a.AccountNumber == command.AccountNumber, cancellationToken)
            ?? throw new NotFoundException("The account was not found.");

        Transaction transaction = account.Deposit(command.Amount);

        context.Transactions.Add(transaction);

        await context.SaveChangesAsync(cancellationToken);

        return new DepositResponse(transaction.Id, transaction.BalanceAfter);
    }
}
