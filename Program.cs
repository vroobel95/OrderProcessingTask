// Interface for order service
using System.Collections.Concurrent;

public static class OrderStore
{
    public static ConcurrentDictionary<int, Order> Orders = new ConcurrentDictionary<int, Order>
    {
        [1] = new Order { Id = 1, Description = "Laptop" },
        [2] = new Order { Id = 2, Description = "Phone" },
    };
}

public interface IOrderService
{
    void ProcessOrder(int orderId);
}

// Interface for order repository
public interface IOrderRepository
{
    string GetOrder(int orderId);
}

public interface ILogger
{
    void LogInfo(string message);
    void LogError(string message);
}

public class ConsoleLogger : ILogger
{     public void LogInfo(string message)
    {
        Console.WriteLine($"{DateTime.UtcNow} Info: {message}");
    }
    public void LogError(string message)
    {
        Console.WriteLine($"{DateTime.UtcNow} Error: {message}");
    }
}

public class OrderService : IOrderService
{
    private readonly ILogger _logger;
    private readonly IOrderRepository _orderRepository;

    public OrderService(ILogger logger, IOrderRepository orderRepository)
    {
        _logger = logger;
        _orderRepository = orderRepository;
    }

    public void ProcessOrder(int orderId)
    {
        _logger.LogInfo($"Processing order with Id: {orderId}");

        var orderDescription = _orderRepository.GetOrder(orderId);
        if (orderDescription != null)
        {
            _logger.LogInfo($"Order description: {orderDescription}");
        }
    }
    }
}

public class OrderRepository : IOrderRepository
{
    private readonly ILogger _logger;

    public OrderRepository(ILogger logger)
    {
        _logger = logger;
    }

    public string GetOrder(int orderId)
    {
        if (orderId <= 0)
        {
            _logger.LogError("Order Id must be greater than zero.");
            throw new ArgumentException("Order Id must be greater than zero.", nameof(orderId));
        }

        _logger.LogInfo($"Getting order with Id: {orderId}");

        if (OrderStore.Orders.TryGetValue(orderId, out var order))
        {
            return order.Description;
        }

        _logger.LogError($"Order with ID {orderId} was not found.");
        throw new KeyNotFoundException($"Order with ID {orderId} was not found.");
    }
}

// Sample Order class
public class Order
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
}

class Program
{
    static void Main(string[] args)
    {
        // TODO: Initialize DI container, services, and repository
        // TODO: Demonstrate multi-threaded order processing
        Console.WriteLine("Order Processing System");

        // Example: Simulate multiple threads processing orders
        Task[] tasks = new Task[3];
        tasks[0] = Task.Run(() => { /* Call ProcessOrder(1) */ });
        tasks[1] = Task.Run(() => { /* Call ProcessOrder(2) */ });
        tasks[2] = Task.Run(() => { /* Call ProcessOrder(-1) */ });
        Task.WaitAll(tasks);

        Console.WriteLine("Processing complete.");
    }
}