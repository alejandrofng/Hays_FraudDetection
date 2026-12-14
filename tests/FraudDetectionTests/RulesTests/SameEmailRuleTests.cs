using FraudDetection.Rules;
using static FraudDetectionTests.TestData;

namespace FraudDetectionTests.RuleTests;

public class SameEmailRuleTests
{
    private readonly SameEmailRule _rule = new();

    [Fact]
    public void GetBuyerIdentity_EquivalentEmailsSameDeal_ReturnsSameIdentity()
    {
        Assert.Equal(
            _rule.GetBuyerIdentity(NewOrder(email: "bugs@bunny.com")),
            _rule.GetBuyerIdentity(NewOrder(email: "B.ugs+10@Bunny.com")));
    }

    [Fact]
    public void GetBuyerIdentity_DifferentDeals_ReturnsDifferentIdentity()
    {
        Assert.NotEqual(_rule.GetBuyerIdentity(NewOrder(dealId: 1)), _rule.GetBuyerIdentity(NewOrder(dealId: 2)));
    }

    [Fact]
    public void GetBuyerIdentity_DifferentAddresses_ReturnsSameIdentity()   // "regardless of street address"
    {
        Assert.Equal(
            _rule.GetBuyerIdentity(NewOrder(street: "123 Sesame St.")),
            _rule.GetBuyerIdentity(NewOrder(street: "99 Other Road")));
    }
}