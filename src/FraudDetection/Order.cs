namespace FraudDetection;

public sealed record Order(
    int OrderId,
    int DealId,
    string Email,
    string Street,
    string City,
    string State,
    string ZipCode,
    string CreditCard
);
