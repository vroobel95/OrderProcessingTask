using Moq;
using Xunit;

namespace OrderProcessingTask.Tests
{
    public class OrderServiceTests
    {
        private readonly Mock<ILogger> _loggerMock;
        private readonly Mock<IOrderRepository> _orderRepositoryMock;
        private readonly Mock<IOrderValidator> _orderValidatorMock;
        private readonly OrderService _orderService;

        public OrderServiceTests()
        {
            _loggerMock = new Mock<ILogger>();
            _orderRepositoryMock = new Mock<IOrderRepository>();
            _orderValidatorMock = new Mock<IOrderValidator>();

            _orderService = new OrderService(
                _loggerMock.Object,
                _orderRepositoryMock.Object,
                _orderValidatorMock.Object);
        }

        [Fact]
        public void ProcessOrder_ValidOrder_LogsDescription()
        {
            // Arrange
            _orderRepositoryMock
                .Setup(r => r.GetOrder(1))
                .Returns("Laptop");

            // Act
            _orderService.ProcessOrder(1);

            // Assert
            _loggerMock.Verify(
                l => l.LogInfo("Processing order with Id: 1"),
                Times.Once);

            _loggerMock.Verify(
                l => l.LogInfo("Order description: Laptop"),
                Times.Once);
        }


        [Fact]
        public void ProcessOrder_InvalidOrder_LogsError()
        {
            // Arrange
            _orderRepositoryMock
                .Setup(r => r.GetOrder(-1))
                .Throws(new ArgumentException("Order Id must be greater than zero."));

            // Act
            _orderService.ProcessOrder(-1);

            // Assert
            _loggerMock.Verify(
                l => l.LogError("Order Id must be greater than zero."),
                Times.Once);
        }

        [Fact]
        public void ProcessOrder_OrderNotFound_LogsError()
        {
            // Arrange
            _orderRepositoryMock
                .Setup(r => r.GetOrder(99))
                .Throws(new KeyNotFoundException("Order not found"));

            // Act
            _orderService.ProcessOrder(99);

            // Assert
            _loggerMock.Verify(
                l => l.LogError("Order not found"),
                Times.Once);
        }

    }
}
