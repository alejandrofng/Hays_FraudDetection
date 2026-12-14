using FraudDetection;

var path = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "sampleInput.txt");

if (!File.Exists(path))
{
    Console.Error.WriteLine($"Input file not found: {path}");
    return 1;
}

var orders = OrderParser.ParseAll(File.ReadLines(path)).ToList();
Console.WriteLine($"Read {orders.Count} orders"); 

return 0;