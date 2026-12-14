using FraudDetection.Normalizers;

namespace FraudDetectionTests;

public class AddressNormalizerTests
{
    [Theory]
    [InlineData("123 Sesame St.", "123 sesame street")]
    [InlineData("123 SeSAME st.", "123 sesame street")]     // case-insensitive
    [InlineData("123 Sesame Street", "123 sesame street")]
    [InlineData("7 Farm Rd.", "7 farm road")]
    [InlineData("7 Farm Road", "7 farm road")]
    [InlineData("  10   Desert  rd ", "10 desert road")]     // extra spaces, no dot
    [InlineData("5 Stanley Street", "5 stanley street")]    // whole words only: "Stanley" is not expanded
    public void NormalizeStreet_ExpandsAbbreviations(string input, string expected)
    {
        Assert.Equal(expected, AddressNormalizer.NormalizeStreet(input));
    }

    [Theory]
    [InlineData("IL", "illinois")]
    [InlineData("Illinois", "illinois")]
    [InlineData("ca", "california")]
    [InlineData("NY", "new york")]
    [InlineData("New York", "new york")]
    [InlineData("TX", "tx")]                                // unknown states are kept as-is
    public void NormalizeState_ExpandsKnownStates(string input, string expected)
    {
        Assert.Equal(expected, AddressNormalizer.NormalizeState(input));
    }

    [Theory]
    [InlineData("New York", "new york")]
    [InlineData("  CHICAGO ", "chicago")]
    public void NormalizeCity_IsCaseInsensitiveAndTrimmed(string input, string expected)
    {
        Assert.Equal(expected, AddressNormalizer.NormalizeCity(input));
    }
}