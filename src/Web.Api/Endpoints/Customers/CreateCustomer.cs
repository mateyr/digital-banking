using Application.Abstractions.Messaging;
using Application.Customers;

namespace Web.Api.Endpoints.Customers;

internal sealed class CreateCustomer : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPost("customers", async (
            CreateCustomerCommand command,
            ICommandHandler<CreateCustomerCommand, CreateCustomerResponse> handler,
            CancellationToken cancellationToken) =>
        {
            CreateCustomerResponse response = await handler.Handle(command, cancellationToken);

            return TypedResults.Created((string?)null, response);
        })
        .WithTags("Customers");
}
