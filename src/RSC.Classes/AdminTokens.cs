using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace RSC.Classes;

public static class AdminTokens
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromHours(8);

    private static readonly ConcurrentDictionary<string, DateTime> Tokens = new();

    public static string Issue() => Issue(DateTime.UtcNow);

    public static string Issue(DateTime now)
    {
        string token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        Tokens[token] = now.Add(Lifetime);
        return token;
    }

    public static bool IsValid(string? token) => IsValid(token, DateTime.UtcNow);

    public static bool IsValid(string? token, DateTime now)
    {
        if (string.IsNullOrWhiteSpace(token))
            return false;

        if (!Tokens.TryGetValue(token, out DateTime expires))
            return false;

        if (now >= expires)
        {
            Tokens.TryRemove(token, out _);
            return false;
        }

        return true;
    }

    public static void Remove(string? token)
    {
        if (!string.IsNullOrWhiteSpace(token))
            Tokens.TryRemove(token, out _);
    }
}
