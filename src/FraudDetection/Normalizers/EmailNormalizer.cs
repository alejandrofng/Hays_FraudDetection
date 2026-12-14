namespace FraudDetection.Normalizers;

public static class EmailNormalizer
{
    // bugs.1+10@Bunny.com -> bugs1@bunny.com
    public static string Normalize(string email)
    {
        var lower = email.Trim().ToLowerInvariant();
        var at = lower.LastIndexOf('@');
        if (at < 0)
        {
            return lower;
        }

        var user = lower[..at];
        var domain = lower[(at + 1)..];

        var plus = user.IndexOf('+');
        if (plus >= 0)
        {
            user = user[..plus];
        }

        return user.Replace(".", "") + "@" + domain;
    }
}