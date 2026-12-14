using FraudDetection.Normalizers;

namespace FraudDetectionTests;

public class EmailNormalizerTests
{
    [Theory]
    [InlineData("bugs@bunny.com", "bugs@bunny.com")]
    [InlineData("BuGS@BuNNy.COM", "bugs@bunny.com")]        // case-insensitive
    [InlineData("bugs.1@bunny.com", "bugs1@bunny.com")]     // dots in the username are ignored
    [InlineData("bugs+10@bunny.com", "bugs@bunny.com")]     // plus and everything after it is ignored
    [InlineData("b.ugs+x.y@bunny.com", "bugs@bunny.com")]   // both tricks together
    [InlineData("bugs@bun.ny.com", "bugs@bun.ny.com")]      // dots in the domain are kept
    [InlineData("  bugs@bunny.com ", "bugs@bunny.com")]     // surrounding whitespace
    public void Normalize_ReturnsCanonicalEmail(string input, string expected)
    {
        Assert.Equal(expected, EmailNormalizer.Normalize(input));
    }
}