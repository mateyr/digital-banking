using System.ComponentModel.DataAnnotations;

using Application.Abstractions.Messaging;
using Application.Accounts;

namespace Web.Api.Endpoints.Accounts;

public sealed record WithdrawRequest
{
    [Range(0.01, double.MaxValue, ErrorMessage = "The amount must be greater than zero.")]
    public required decimal Amount { get; init; }
}

internal sealed class Withdraw : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPost("accounts/{accountNumber}/withdrawals", async (
            string accountNumber,
            WithdrawRequest request,
            ICommandHandler<WithdrawCommand, WithdrawResponse> handler,
            CancellationToken cancellationToken) =>
        {
            WithdrawResponse response = await handler.Handle(
                new WithdrawCommand(accountNumber, request.Amount), cancellationToken);

            return TypedResults.Created((string?)null, response);
        })
        .WithTags("Accounts")
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
}
