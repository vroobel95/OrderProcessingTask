# Order Processing Task

A multi-threaded order processing system built with .NET 9, demonstrating SOLID principles, dependency injection, and concurrent order management.

## Project Overview

This project implements a robust order processing system that:
- Manages orders with CRUD operations using thread-safe concurrent collections
- Processes orders asynchronously across multiple threads
- Validates orders before processing
- Provides configurable logging with different log levels
- Uses manual dependency injection with a custom service container
- Follows SOLID principles and clean architecture

## How to Run

### Prerequisites
- .NET 9 SDK installed
- Visual Studio 2022 or later (or any IDE that supports .NET 9)

### Running the Application

1. Clone the repository:
```bash
git clone https://github.com/vroobel95/OrderProcessingTask.git
cd OrderProcessingTask
```

2. Configure the application (optional):
Edit `appsettings.json` to set the desired log level:
```json
{
  "LogLevel": "Error"  // Options: "Info" or "Error"
}
```

3. Build and run the application:
```bash
cd OrderProcessingTask
dotnet build
dotnet run
```

### Running Tests

Run the unit tests using:
```bash
cd OrderProcessingTask.Tests
dotnet test
```

Or run tests from the entire solution:
```bash
dotnet test
```

## Architecture

### System Architecture Diagram

```mermaid
graph TB
    subgraph "Entry Point"
        A[Program.cs/Main]
    end
    
    subgraph "Configuration"
        B[appsettings.json]
        C[ConfigurationBuilder]
    end
    
    subgraph "Dependency Injection"
        D[ServiceContainer]
    end
    
    subgraph "Business Layer"
        E[IOrderService]
        F[OrderService]
    end
    
    subgraph "Validation"
        G[IOrderValidator]
        H[OrderValidator]
    end
    
    subgraph "Data Access Layer"
        I[IOrderRepository]
        J[OrderRepository]
    end
    
    subgraph "Cross-Cutting Concerns"
        K[ILogger]
        L[ConsoleLogger]
    end
    
    subgraph "Data Store"
        M[OrderStore]
        N[ConcurrentDictionary]
    end
    
    subgraph "Domain Model"
        O[Order]
    end
    
    A -->|Reads| B
    A -->|Uses| C
    C -->|Provides Config| D
    A -->|Creates Services| D
    D -->|Registers & Resolves| E
    D -->|Registers & Resolves| G
    D -->|Registers & Resolves| I
    D -->|Registers & Resolves| K
    
    E -.implements.- F
    F -->|Uses| K
    F -->|Uses| I
    F -->|Uses| G
    
    G -.implements.- H
    
    I -.implements.- J
    J -->|Uses| K
    J -->|Accesses| M
    
    K -.implements.- L
    
    M -->|Contains| N
    N -->|Stores| O
    
    F -->|ProcessOrder| O
    F -->|CreateOrder| O
```

### Component Descriptions

#### **Interfaces**
- `IOrderService`: Defines order processing and creation operations
- `IOrderRepository`: Defines data access operations for orders
- `IOrderValidator`: Defines order validation logic
- `ILogger`: Defines logging operations

#### **Implementations**
- `OrderService`: Core business logic for order processing
- `OrderRepository`: Data access layer with thread-safe operations
- `OrderValidator`: Validates order IDs (must be > 0)
- `ConsoleLogger`: Configurable console logging with Info/Error levels

#### **Data Store**
- `OrderStore`: Static, thread-safe concurrent dictionary for order storage
- `Order`: Domain model representing an order

#### **Infrastructure**
- `ServiceContainer`: Manual dependency injection container
- Configuration from `appsettings.json`

### Key Design Patterns
- **Dependency Injection**: Manual DI container for loose coupling
- **Repository Pattern**: Abstraction of data access
- **Strategy Pattern**: Validator interface for extensible validation
- **Singleton Pattern**: Static OrderStore for shared state

## Completed Bonus Tasks

### 1. Add Order (CRUD Operations)
- **Implementation**: `CreateOrder` method in `OrderService`
- **Features**:
  - Adds new orders to the concurrent dictionary
  - Validates that order IDs don't already exist
  - Thread-safe operations using `ConcurrentDictionary`
  - Proper error handling and logging

### 2. IOrderValidator Interface
- **Implementation**: `IOrderValidator` interface with `OrderValidator` class
- **Features**:
  - Validates order IDs (must be greater than 0)
  - Integrated into `OrderService` for validation before processing
  - Extensible design for adding custom validation rules
  - Follows Interface Segregation Principle

### 3. Unit Tests
- **Framework**: xUnit with Moq for mocking
- **Test Coverage**:
  - `ProcessOrder_ValidOrder_LogsDescription`: Tests successful order processing
  - `ProcessOrder_InvalidOrder_LogsError`: Tests error handling for invalid orders
  - `ProcessOrder_OrderNotFound_LogsError`: Tests error handling for missing orders
- **Features**:
  - Mock-based testing for isolated unit tests
  - Verification of logging behavior
  - Tests for both success and error scenarios

### 4. Configuration via appsettings.json
- **Implementation**: Integration with `Microsoft.Extensions.Configuration`
- **Features**:
  - Configurable log levels: `Info` or `Error`
  - Loads configuration at application startup
  - Affects logger behavior throughout the application
  - Example configuration:
    ```json
    {
      "LogLevel": "Error"
    }
    ```

## Technologies Used
- **.NET 9**: Latest .NET framework
- **C#**: Primary programming language
- **xUnit**: Unit testing framework
- **Moq**: Mocking framework for unit tests
- **Microsoft.Extensions.Configuration**: Configuration management
- **ConcurrentDictionary**: Thread-safe collections

## Project Structure
```
OrderProcessingTask/
├── OrderProcessingTask/
│   ├── Program.cs              # Main application with all classes
│   ├── appsettings.json        # Configuration file
│   └── OrderProcessingTask.csproj
├── OrderProcessingTask.Tests/
│   ├── OrderServiceTests.cs    # Unit tests
│   └── OrderProcessingTask.Tests.csproj
└── README.md
```

## Features Demonstrated
- Multi-threaded order processing
- Thread-safe concurrent operations
- SOLID principles implementation
- Dependency Injection without external frameworks
- Error handling and logging
- Unit testing with mocks
- Configuration-based setup

## License
This is a demonstration project.
