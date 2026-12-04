using System.ComponentModel.DataAnnotations;

using Application.Abstractions.Messaging;
using Application.Accounts;

namespace Web.Api.Endpoints.Accounts;

public sealed record DepositRequest
{
    [Range(0.01, double.MaxValue, ErrorMessage = "The amount must be greater than zero.")]
    public required decimal Amount { get; init; }
}

internal sealed class Deposit : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPost("accounts/{accountNumber}/deposits", async (
            string accountNumber,
            DepositRequest request,
            ICommandHandler<DepositCommand, DepositResponse> handler,
            CancellationToken cancellationToken) =>
        {
            DepositResponse response = await handler.Handle(
                new DepositCommand(accountNumber, request.Amount), cancellationToken);

            return TypedResults.Created((string?)null, response);
        })
        .WithTags("Accounts")
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
}
