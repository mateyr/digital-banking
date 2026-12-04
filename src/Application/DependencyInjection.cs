using Application.Abstractions.Messaging;
using Application.Accounts;
using Application.Customers;

using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICommandHandler<CreateCustomerCommand, CreateCustomerResponse>, CreateCustomerHandler>();
        services.AddScoped<ICommandHandler<CreateAccountCommand, CreateAccountResponse>, CreateAccountHandler>();
        services.AddScoped<IQueryHandler<GetBalanceQuery, GetBalanceResponse>, GetBalanceHandler>();

        services.AddSingleton<AccountNumberGenerator>();

        return services;
    }
}
