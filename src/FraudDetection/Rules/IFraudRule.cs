using FraudDetection.Domain;

namespace FraudDetection.Rules;

// Defines when two orders belong to the same buyer for the same deal
public interface IFraudRule
{
    string GetBuyerIdentity(Order order);
}