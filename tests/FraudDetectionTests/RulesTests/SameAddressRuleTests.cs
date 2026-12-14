using FraudDetection.Rules;
using static FraudDetectionTests.TestData;

namespace FraudDetectionTests.RuleTests;

public class SameAddressRuleTests
{
    private readonly SameAddressRule _rule = new();

    [Fact]
    public void GetKey_EquivalentAddressesSameDeal_ReturnsSameKey()
    {
        Assert.Equal(
            _rule.GetBuyerIdentity(NewOrder(street: "123 Sesame St.", state: "IL")),
            _rule.GetBuyerIdentity(NewOrder(street: "123 SESAME Street", state: "Illinois")));
    }

    [Fact]
    public void GetKey_DifferentZip_ReturnsDifferentKeys()
    {
        Assert.NotEqual(_rule.GetBuyerIdentity(NewOrder(zip: "10011")), _rule.GetBuyerIdentity(NewOrder(zip: "10012")));
    }

    [Fact]
    public void GetKey_DifferentEmails_ReturnsSameKey()
    {
        Assert.Equal(
            _rule.GetBuyerIdentity(NewOrder(email: "bugs@bunny.com")),
            _rule.GetBuyerIdentity(NewOrder(email: "elmer@fudd.com")));
    }
}