using FraudDetection.Domain;
using FraudDetection.Rules;

namespace FraudDetection;

public sealed class FraudDetector(IEnumerable<IFraudRule> rules)
{
    public IReadOnlyList<int> Detect(IEnumerable<Order> orders)
    {
        var orderList = orders.ToList();
        var fraudulent = new HashSet<int>();

        foreach (var rule in rules)
        {
            var groups = orderList.GroupBy(rule.GetBuyerIdentity);

            foreach (var group in groups)
            {
                var distinctCards = group.Select(o => o.CreditCard).Distinct().Count();
                if (distinctCards > 1)
                {
                    foreach (var order in group)
                    {
                        fraudulent.Add(order.OrderId);
                    }
                }
            }
        }

        return fraudulent.Order().ToList();
    }
}