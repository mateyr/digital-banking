using System.ComponentModel.DataAnnotations;

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;

using Domain.Customers;

namespace Application.Customers;

public sealed record CreateCustomerCommand : ICommand<CreateCustomerResponse>, IValidatableObject
{
    [Required]
    public required string FullName { get; init; }

    public required DateOnly DateOfBirth { get; init; }

    [EnumDataType(typeof(Gender))]
    public required Gender Gender { get; init; }

    [Range(0, double.MaxValue, ErrorMessage = "The monthly income cannot be negative.")]
    public required decimal MonthlyIncome { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateOfBirth > DateOnly.FromDateTime(DateTime.Today))
        {
            yield return new ValidationResult(
                "The date of birth cannot be in the future.", [nameof(DateOfBirth)]);
        }
    }
}

public sealed record CreateCustomerResponse(Guid Id);

internal sealed class CreateCustomerHandler(IApplicationDbContext context)
    : ICommandHandler<CreateCustomerCommand, CreateCustomerResponse>
{
    public async Task<CreateCustomerResponse> Handle(
        CreateCustomerCommand command, CancellationToken cancellationToken)
    {
        var customer = new Customer
        {
            Id = Guid.CreateVersion7(),
            FullName = command.FullName,
            DateOfBirth = command.DateOfBirth,
            Gender = command.Gender,
            MonthlyIncome = command.MonthlyIncome
        };

        context.Customers.Add(customer);

        await context.SaveChangesAsync(cancellationToken);

        return new CreateCustomerResponse(customer.Id);
    }
}
