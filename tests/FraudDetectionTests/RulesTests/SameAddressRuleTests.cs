using FraudDetection.Rules;
using static FraudDetectionTests.TestData;

namespace FraudDetectionTests.RuleTests;

public class SameAddressRuleTests
{
    private readonly SameAddressRule _rule = new();

    [Fact]
    public void GetBuyerIdentity_EquivalentAddressesSameDeal_ReturnsSameIdentity()
    {
        Assert.Equal(
            _rule.GetBuyerIdentity(NewOrder(street: "123 Sesame St.", state: "IL")),
            _rule.GetBuyerIdentity(NewOrder(street: "123 SESAME Street", state: "Illinois")));
    }

    [Fact]
    public void GetBuyerIdentity_DifferentZip_ReturnsDifferentIdentity()
    {
        Assert.NotEqual(_rule.GetBuyerIdentity(NewOrder(zip: "10011")), _rule.GetBuyerIdentity(NewOrder(zip: "10012")));
    }

    [Fact]
    public void GetBuyerIdentity_DifferentEmails_ReturnsSameIdentity()
    {
        Assert.Equal(
            _rule.GetBuyerIdentity(NewOrder(email: "bugs@bunny.com")),
            _rule.GetBuyerIdentity(NewOrder(email: "elmer@fudd.com")));
    }
}