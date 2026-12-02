namespace RSC.Classes;

public static class ApiLock
{
    public const string LoginMessage = "Please log in first.";

    private static readonly string[] LockedMethods = { "POST", "PUT", "PATCH", "DELETE" };
    private static readonly string[] OpenPaths = { "/api/auth/login" };

    public static bool NeedsLogin(string method, string path)
    {
        if (!path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
            return false;

        string cleanPath = path.TrimEnd('/');
        if (OpenPaths.Any(open => string.Equals(open, cleanPath, StringComparison.OrdinalIgnoreCase)))
            return false;

        return LockedMethods.Contains(method.ToUpperInvariant());
    }

    public static string? ReadToken(string? authorizationHeader)
    {
        const string prefix = "Bearer ";
        if (authorizationHeader == null || !authorizationHeader.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            return null;

        string token = authorizationHeader.Substring(prefix.Length).Trim();
        return token == "" ? null : token;
    }
}
