using FraudDetection.Domain;
using FraudDetection.Normalizers;

namespace FraudDetection.Rules;

public sealed class SameAddressRule : IFraudRule
{
    public string GetBuyerIdentity(Order order) =>
        string.Join('|',
            order.DealId,
            AddressNormalizer.NormalizeStreet(order.Street),
            AddressNormalizer.NormalizeCity(order.City),
            AddressNormalizer.NormalizeState(order.State),
            order.ZipCode.Trim());
}