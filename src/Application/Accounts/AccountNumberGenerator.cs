using System.Globalization;

namespace Application.Accounts;

internal sealed class AccountNumberGenerator
{
    // Starts at a random number and increases by one, so numbers do not repeat until all 10,000 are used.
    private uint _sequence = (uint)Random.Shared.Next(10_000);

    public string Generate()
    {
        string date = DateTime.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        uint number = Interlocked.Increment(ref _sequence) % 10_000;

        return $"ACC-{date}-{number:D4}";
    }
}
