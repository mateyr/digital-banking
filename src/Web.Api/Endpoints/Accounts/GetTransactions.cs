using Application.Abstractions.Messaging;
using Application.Accounts;

namespace Web.Api.Endpoints.Accounts;

internal static class GetTransactions
{
    public static void MapGetTransactions(this IEndpointRouteBuilder app) =>
        app.MapGet("accounts/{accountNumber}/transactions", async (
            string accountNumber,
            IQueryHandler<GetTransactionsQuery, List<TransactionResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            List<TransactionResponse> response = await handler.Handle(
                new GetTransactionsQuery(accountNumber), cancellationToken);

            return TypedResults.Ok(response);
        })
        .WithTags("Accounts")
        .ProducesProblem(StatusCodes.Status404NotFound);
}
