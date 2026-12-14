using FraudDetection;
using FraudDetection.Parser;
using FraudDetection.Rules;

var path = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "sampleInput.txt");

if (!File.Exists(path))
{
    Console.Error.WriteLine($"Input file not found: {path}");
    return 1;
}

var orders = OrderParser.ParseAll(File.ReadLines(path));

IFraudRule[] rules = [new SameEmailRule(), new SameAddressRule()];
var detector = new FraudDetector(rules);

var fraudulentIds = detector.Detect(orders);
Console.WriteLine(string.Join(",", fraudulentIds));

return 0;