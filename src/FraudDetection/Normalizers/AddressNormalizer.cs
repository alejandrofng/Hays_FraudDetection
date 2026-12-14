namespace FraudDetection.Normalizers;

public static class AddressNormalizer
{
    private static readonly Dictionary<string, string> StreetWords = new()
    {
        ["st"] = "street",
        ["rd"] = "road",
    };

    private static readonly Dictionary<string, string> States = new()
    {
        ["il"] = "illinois",
        ["ca"] = "california",
        ["ny"] = "new york",
    };

    // "123 Sesame St." -> "123 sesame street"
    public static string NormalizeStreet(string street)
    {
        var words = street.Trim().ToLowerInvariant()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(w => w.TrimEnd('.'))
            .Select(w => StreetWords.GetValueOrDefault(w, w));

        return string.Join(' ', words);
    }

    // "IL" -> "illinois", "Illinois" -> "illinois"
    public static string NormalizeState(string state)
    {
        var lower = state.Trim().ToLowerInvariant();
        return States.GetValueOrDefault(lower, lower);
    }

    public static string NormalizeCity(string city) => city.Trim().ToLowerInvariant();
}