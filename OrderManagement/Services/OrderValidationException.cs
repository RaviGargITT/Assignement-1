namespace OrderManagement;

public sealed class OrderValidationException(string message) : Exception(message);
