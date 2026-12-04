using Application.Abstractions.Data;
using Application.Abstractions.Messaging;

using Domain.Errors;

using Microsoft.EntityFrameworkCore;

namespace Application.Accounts;

public sealed record GetBalanceQuery(string AccountNumber) : IQuery<GetBalanceResponse>;

public sealed record GetBalanceResponse(decimal Balance);

internal sealed class GetBalanceHandler(IApplicationDbContext context)
    : IQueryHandler<GetBalanceQuery, GetBalanceResponse>
{
    public async Task<GetBalanceResponse> Handle(GetBalanceQuery query, CancellationToken cancellationToken)
    {
        GetBalanceResponse? response = await context.Accounts
            .Where(a => a.AccountNumber == query.AccountNumber)
            .Select(a => new GetBalanceResponse(a.Balance))
            .SingleOrDefaultAsync(cancellationToken);

        return response ?? throw new NotFoundException("The account was not found.");
    }
}
