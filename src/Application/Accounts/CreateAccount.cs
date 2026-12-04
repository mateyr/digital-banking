using System.ComponentModel.DataAnnotations;

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;

using Domain.Accounts;
using Domain.Errors;

using Microsoft.EntityFrameworkCore;

namespace Application.Accounts;

public sealed record CreateAccountCommand : ICommand<CreateAccountResponse>, IValidatableObject
{
    public required Guid CustomerId { get; init; }

    [Range(0, (double)Account.MaxAmount, ErrorMessage = "The initial balance must be between {1} and {2}.")]
    public required decimal InitialBalance { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (decimal.Round(InitialBalance, 2) != InitialBalance)
        {
            yield return new ValidationResult(
                "The initial balance cannot have more than two decimal places.", [nameof(InitialBalance)]);
        }
    }
}

public sealed record CreateAccountResponse(string AccountNumber);

internal sealed class CreateAccountHandler(
    IApplicationDbContext context,
    AccountNumberGenerator accountNumberGenerator)
    : ICommandHandler<CreateAccountCommand, CreateAccountResponse>
{
    public async Task<CreateAccountResponse> Handle(
        CreateAccountCommand command, CancellationToken cancellationToken)
    {
        if (!await context.Customers.AnyAsync(c => c.Id == command.CustomerId, cancellationToken))
        {
            throw new NotFoundException("The customer was not found.");
        }

        var account = new Account
        {
            Id = Guid.CreateVersion7(),
            CustomerId = command.CustomerId,
            AccountNumber = await GetAvailableAccountNumber(cancellationToken),
            Balance = command.InitialBalance
        };

        context.Accounts.Add(account);

        await context.SaveChangesAsync(cancellationToken);

        return new CreateAccountResponse(account.AccountNumber);
    }

    private async Task<string> GetAvailableAccountNumber(CancellationToken cancellationToken)
    {
        // There are only 10,000 account numbers per day.
        for (int attempt = 0; attempt < 10_000; attempt++)
        {
            string accountNumber = accountNumberGenerator.Generate();

            if (!await context.Accounts.AnyAsync(a => a.AccountNumber == accountNumber, cancellationToken))
            {
                return accountNumber;
            }
        }

        throw new AccountLimitReachedException();
    }
}
