using Application.Abstractions.Data;
using Application.Abstractions.Messaging;

using Domain.Accounts;
using Domain.Errors;

using Microsoft.EntityFrameworkCore;

namespace Application.Accounts;

public sealed record GetTransactionsQuery(string AccountNumber) : IQuery<List<TransactionResponse>>;

public sealed record TransactionResponse(
    Guid Id,
    TransactionType Type,
    decimal Amount,
    decimal BalanceAfter,
    DateTime CreatedAt);

internal sealed class GetTransactionsHandler(IApplicationDbContext context)
    : IQueryHandler<GetTransactionsQuery, List<TransactionResponse>>
{
    public async Task<List<TransactionResponse>> Handle(
        GetTransactionsQuery query, CancellationToken cancellationToken)
    {
        Guid accountId = await context.Accounts
            .Where(a => a.AccountNumber == query.AccountNumber)
            .Select(a => (Guid?)a.Id)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("The account was not found.");

        return await context.Transactions
            .Where(t => t.AccountId == accountId)
            .OrderBy(t => t.CreatedAt)
            .Select(t => new TransactionResponse(
                t.Id,
                t.Type,
                t.Amount,
                t.BalanceAfter,
                // SQLite does not store that the date is UTC.
                DateTime.SpecifyKind(t.CreatedAt, DateTimeKind.Utc)))
            .ToListAsync(cancellationToken);
    }
}
