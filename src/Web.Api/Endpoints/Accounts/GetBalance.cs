using Application.Abstractions.Messaging;
using Application.Accounts;

namespace Web.Api.Endpoints.Accounts;

internal static class GetBalance
{
    public static void MapGetBalance(this IEndpointRouteBuilder app) =>
        app.MapGet("accounts/{accountNumber}/balance", async (
            string accountNumber,
            IQueryHandler<GetBalanceQuery, GetBalanceResponse> handler,
            CancellationToken cancellationToken) =>
        {
            GetBalanceResponse response = await handler.Handle(new GetBalanceQuery(accountNumber), cancellationToken);

            return TypedResults.Ok(response);
        })
        .WithTags("Accounts")
        .ProducesProblem(StatusCodes.Status404NotFound);
}
