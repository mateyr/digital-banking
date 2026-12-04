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
        services.AddScoped<ICommandHandler<DepositCommand, DepositResponse>, DepositHandler>();
        services.AddScoped<ICommandHandler<WithdrawCommand, WithdrawResponse>, WithdrawHandler>();
        services.AddScoped<IQueryHandler<GetBalanceQuery, GetBalanceResponse>, GetBalanceHandler>();
        services.AddScoped<IQueryHandler<GetTransactionsQuery, List<TransactionResponse>>, GetTransactionsHandler>();

        services.AddSingleton<AccountNumberGenerator>();

        return services;
    }
}
