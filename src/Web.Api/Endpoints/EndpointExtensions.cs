namespace Web.Api.Endpoints;

internal static class EndpointExtensions
{
    // Finds every class that implements IEndpoint and maps it.
    public static void MapEndpoints(this IEndpointRouteBuilder app)
    {
        IEnumerable<Type> endpointTypes = typeof(IEndpoint).Assembly
            .GetTypes()
            .Where(type => type.IsClass && type.IsAssignableTo(typeof(IEndpoint)));

        foreach (Type type in endpointTypes)
        {
            var endpoint = (IEndpoint)Activator.CreateInstance(type)!;

            endpoint.MapEndpoint(app);
        }
    }
}
