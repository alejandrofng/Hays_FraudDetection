using FraudDetection.Domain;

namespace FraudDetectionTests;

internal static class TestData
{
    public static Order NewOrder(int orderId = 1, int dealId = 1, string email = "bugs@bunny.com",
        string street = "123 Sesame St.", string city = "New York", string state = "NY",
        string zip = "10011", string creditCard = "111") =>
        new(orderId, dealId, email, street, city, state, zip, creditCard);
}