using System.Collections.Concurrent;
using Microsoft.Extensions.Configuration;

public static class OrderStore
{
    public static ConcurrentDictionary<int, Order> Orders = new ConcurrentDictionary<int, Order>
    {
        [1] = new Order { Id = 1, Description = "Laptop" },
        [2] = new Order { Id = 2, Description = "Phone" },
    };
}

public enum LogLevel
{
    Info,
    Error
}

// Interface for order service
public interface IOrderService
{
    void ProcessOrder(int orderId);

    void CreateOrder(Order order);
}

// Interface for order repository
public interface IOrderRepository
{
    string GetOrder(int orderId);

    void AddOrder(Order order);
}

public interface IOrderValidator
{   
    bool IsValid(int orderId);
}

public interface ILogger
{
    void LogInfo(string message);
    void LogError(string message);
}

public class ConsoleLogger : ILogger
{
    private readonly LogLevel _logLevel;

    public ConsoleLogger(LogLevel logLevel)
    {
        _logLevel = logLevel;
    }

    public void LogInfo(string message)
    {
        if (_logLevel == LogLevel.Error)
            return;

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
    private readonly IOrderValidator _orderValidator;

    public OrderService(ILogger logger, IOrderRepository orderRepository, IOrderValidator orderValidator)
    {
        _logger = logger;
        _orderRepository = orderRepository;
        _orderValidator = orderValidator;
    }

    public void CreateOrder(Order order)
    {
        _logger.LogInfo($"Creating order with Id: {order.Id}");

        try
        {
            _orderRepository.AddOrder(order);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Unexpected error processing order {order.Id}: {ex.Message}");
        }
    }

    public void ProcessOrder(int orderId)
    {
        _logger.LogInfo($"Processing order with Id: {orderId}");

        if (!_orderValidator.IsValid(orderId))
        {
            _logger.LogError($"Invalid order Id: {orderId}");
            return;
        }

        try
        {
            var orderDescription = _orderRepository.GetOrder(orderId);
            if (orderDescription != null)
            {
                _logger.LogInfo($"Order description: {orderDescription}");
            }
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogError(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Unexpected error processing order {orderId}: {ex.Message}");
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

    public void AddOrder(Order order)
    {
        if (OrderStore.Orders.FirstOrDefault(o => o.Value.Id == order.Id).Value != null)
        {
            throw new ArgumentException($"Order with ID {order.Id} already exists.", nameof(order.Id));
        }

        OrderStore.Orders.TryAdd(OrderStore.Orders.Count + 1, order);
        _logger.LogInfo($"Order with ID {order.Id} was added.");
    }

    public string GetOrder(int orderId)
    {
        _logger.LogInfo($"Getting order with Id: {orderId}");

        if (OrderStore.Orders.TryGetValue(orderId, out var order))
        {
            return order.Description;
        }

        throw new KeyNotFoundException($"Order with ID {orderId} was not found.");
    }
}

public class OrderValidator : IOrderValidator
{
    public bool IsValid(int orderId)
    {
        return orderId > 0;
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

    public static (IOrderService, ILogger) CreateServices(LogLevel logLevel)
    {
        var container = new ServiceContainer();

        container.Register<ILogger>(new ConsoleLogger(logLevel));
        container.Register<IOrderRepository>(
            new OrderRepository(container.Resolve<ILogger>())
        );
        container.Register<IOrderValidator>(new OrderValidator());

        container.Register<IOrderService>(
            new OrderService(
                container.Resolve<ILogger>(),
                container.Resolve<IOrderRepository>(),
                container.Resolve<IOrderValidator>())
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
    static void Main(string[] args)
    {
        // TODO: Initialize DI container, services, and repository
        var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        var logLevel = Enum.Parse<LogLevel>(configuration["LogLevel"], ignoreCase: true);

        var (orderService, logger) = ServiceContainer.CreateServices(logLevel);

        // TODO: Demonstrate multi-threaded order processing
        Console.WriteLine("Order Processing System");

        // Example: Simulate multiple threads processing orders
        Task[] tasks = new Task[5];
        tasks[0] = Task.Run(() => { orderService.ProcessOrder(1); });
        tasks[1] = Task.Run(() => { orderService.ProcessOrder(2); });
        tasks[2] = Task.Run(() => { orderService.ProcessOrder(-1); });
        tasks[3] = Task.Run(() => { orderService.CreateOrder(new Order { Id = 3, Description = "Tablet" }); });
        tasks[4] = Task.Run(() => { orderService.ProcessOrder(3); });

        Task.WaitAll(tasks);

        logger.LogInfo("All orders processed.");
        Console.WriteLine("Processing complete.");
    }
}