namespace Domain.Accounts;

public sealed class Account
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public required string AccountNumber { get; set; }
    public decimal Balance { get; set; }
}
