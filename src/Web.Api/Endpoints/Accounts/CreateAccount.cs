using Application.Abstractions.Messaging;
using Application.Accounts;

namespace Web.Api.Endpoints.Accounts;

internal sealed class CreateAccount : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPost("accounts", async (
            CreateAccountCommand command,
            ICommandHandler<CreateAccountCommand, CreateAccountResponse> handler,
            CancellationToken cancellationToken) =>
        {
            CreateAccountResponse response = await handler.Handle(command, cancellationToken);

            return TypedResults.Created((string?)null, response);
        })
        .WithTags("Accounts")
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound);
}
