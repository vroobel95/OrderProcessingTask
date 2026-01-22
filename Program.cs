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
    Task ProcessOrder(int orderId);
}

// Interface for order repository
public interface IOrderRepository
{
    Task<string> GetOrder(int orderId);
}

public interface ILogger
{
    void LogInfo(string message);
    void LogError(string message);
}

public class ConsoleLogger : ILogger
{     
    public void LogInfo(string message)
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

    public async Task ProcessOrder(int orderId)
    {
        _logger.LogInfo($"Processing order with Id: {orderId}");

        var orderDescription = await _orderRepository.GetOrder(orderId);
        if (orderDescription != null)
        {
            _logger.LogInfo($"Order description: {orderDescription}");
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

    public async Task<string> GetOrder(int orderId)
    {
        await Task.Delay(300);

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

public class ServiceContainer
{
    private readonly Dictionary<Type, object> _services = new();

    public void Register<T>(T instance)
    {
        _services[typeof(T)] = instance!;
    }

    public T Resolve<T>()
    {
        return (T)_services[typeof(T)];
    }

    public static (IOrderService, ILogger) CreateServices()
    {
        var container = new ServiceContainer();

        container.Register<ILogger>(new ConsoleLogger());
        container.Register<IOrderRepository>(
            new OrderRepository(container.Resolve<ILogger>())
        );
        container.Register<IOrderService>(
            new OrderService(
                container.Resolve<ILogger>(),
                container.Resolve<IOrderRepository>())
        );

        return (
            container.Resolve<IOrderService>(),
            container.Resolve<ILogger>()
        );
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
    static async Task Main(string[] args)
    {
        // TODO: Initialize DI container, services, and repository
        var (orderService, logger) = ServiceContainer.CreateServices();

        // TODO: Demonstrate multi-threaded order processing
        Console.WriteLine("Order Processing System");

        // Example: Simulate multiple threads processing orders
        Task[] tasks = new Task[3];
        tasks[0] = Task.Run(async () => { await orderService.ProcessOrder(1); });
        tasks[1] = Task.Run(async () => { await orderService.ProcessOrder(2); });
        tasks[2] = Task.Run(async () => { await orderService.ProcessOrder(-1); });

        try
        {
            await Task.WhenAll(tasks);
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
        }

        logger.LogInfo("All orders processed.");
        Console.WriteLine("Processing complete.");
    }
}