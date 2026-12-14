using FraudDetection.Domain;
using FraudDetection.Normalizers;

namespace FraudDetection.Rules
{
    public sealed class SameEmailRule: IFraudRule
    {
        public string GetBuyerIdentity(Order order) =>
            $"{order.DealId}|{EmailNormalizer.Normalize(order.Email)}";
    }
}
