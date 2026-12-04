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

    [Range(0, double.MaxValue, ErrorMessage = "The initial balance cannot be negative.")]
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

        string accountNumber;

        do
        {
            accountNumber = accountNumberGenerator.Generate();
        }
        while (await context.Accounts.AnyAsync(a => a.AccountNumber == accountNumber, cancellationToken));

        var account = new Account
        {
            Id = Guid.CreateVersion7(),
            CustomerId = command.CustomerId,
            AccountNumber = accountNumber,
            Balance = command.InitialBalance
        };

        context.Accounts.Add(account);

        await context.SaveChangesAsync(cancellationToken);

        return new CreateAccountResponse(account.AccountNumber);
    }
}
