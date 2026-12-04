using Application.Accounts;

namespace UnitTests;

public class AccountNumberGeneratorTests
{
    private readonly AccountNumberGenerator _generator = new();

    [Fact]
    public void Generate_ReturnsExpectedFormat()
    {
        string accountNumber = _generator.Generate();

        Assert.Equal(17, accountNumber.Length);
        Assert.StartsWith($"ACC-{DateTime.Today:yyyyMMdd}-", accountNumber);
        Assert.Matches("^[0-9]{4}$", accountNumber[^4..]);
    }

    [Fact]
    public void Generate_DoesNotRepeatNumbers()
    {
        var accountNumbers = Enumerable.Range(0, 1_000).Select(_ => _generator.Generate()).ToList();

        Assert.Distinct(accountNumbers);
    }
}
