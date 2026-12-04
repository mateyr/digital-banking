namespace Domain.Customers;

public sealed class Customer
{
    public Guid Id { get; set; }
    public required string FullName { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public decimal MonthlyIncome { get; set; }
}
