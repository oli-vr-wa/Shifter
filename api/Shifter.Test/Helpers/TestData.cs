using System.Collections.Concurrent;

namespace Shifter.Test.Helpers;

public static class TestData
{
    private static readonly int[] AbnWeights = [10, 1, 3, 5, 7, 9, 11, 13, 15, 17, 19];
    private static readonly ConcurrentDictionary<string, byte> UsedAbns = new();

    /// <summary>
    /// Validates an Australian Business Number (ABN) using the standard algorithm.
    /// </summary>
    /// <param name="abn">The ABN to validate.</param>
    /// <returns>True if the ABN is valid; otherwise, false.</returns>
    public static bool IsValidAbn(string abn)
    {
        if (abn.Length != 11 || !abn.All(char.IsDigit)) return false;

        int sum = 0;
        for (int i = 0; i < 11; i++)
        {
            var digit = abn[i] - '0';
            if (i == 0) digit -= 1; 
            sum += digit * AbnWeights[i];
        }
        return sum % 89 == 0;
    }

    /// <summary>
    /// Generates a new unique Australian Business Number (ABN) that is valid according to the ABN validation algorithm.
    /// </summary>
    /// <returns>A new unique valid ABN.</returns>
    public static string NewAbn()
    {
        while (true)         
        {
            var candidate = Random.Shared.NextInt64(10_000_000_000, 100_000_000_000).ToString();
            if (IsValidAbn(candidate) && UsedAbns.TryAdd(candidate, 0))
            {
                return candidate;
            }
        }
    }

    public static string NewEmail() => $"{Guid.NewGuid()}N@test.com";
    public static string NewCompanyName() => $"Co-{Guid.NewGuid():N}";
}
