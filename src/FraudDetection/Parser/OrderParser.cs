using FraudDetection.Domain;

namespace FraudDetection.Parser;

public static class OrderParser
{
    private const int FieldCount = 8;

    public static Order Parse(string line)
    {
        var fields = line.Split(',');
        if (fields.Length != FieldCount)
        {
            throw new FormatException($"Expected {FieldCount} fields but got {fields.Length}: '{line}'");
        }

        return new Order(
            OrderId: int.Parse(fields[0]),
            DealId: int.Parse(fields[1]),
            Email: fields[2].Trim(),
            Street: fields[3].Trim(),
            City: fields[4].Trim(),
            State: fields[5].Trim(),
            ZipCode: fields[6].Trim(),
            CreditCard: fields[7].Trim());
    }
    public static IEnumerable<Order> ParseAll(IEnumerable<string> lines) =>
        lines.Skip(1)     // first line is the record count, the rest are orders
             .Where(l => !string.IsNullOrWhiteSpace(l))
             .Select(Parse);
}