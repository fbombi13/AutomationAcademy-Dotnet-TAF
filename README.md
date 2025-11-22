# Novice - Test Automation Framework

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![NUnit](https://img.shields.io/badge/NUnit-4.3.2-22B14C)
![Selenium](https://img.shields.io/badge/Selenium-4.38.0-43B02A)
![Serilog](https://img.shields.io/badge/Serilog-4.3.0-0080FF)
![License](https://img.shields.io/badge/license-MIT-green)

**Novice** is a test automation framework built with .NET 10, designed to facilitate the creation and execution of UI tests using Selenium WebDriver with a robust logging system powered by Serilog.

## 📋 Table of Contents

- [Architecture](#-architecture)
- [Libraries and Dependencies](#-libraries-and-dependencies)
- [Project Structure](#-project-structure)
- [Configuration](#-configuration)
- [Installation](#-installation)
- [Basic Usage](#-basic-usage)
- [Logging](#-logging)
- [Environments](#-environments)

## 🏗️ Architecture

The project follows a modular architecture organized in layers:

```
Novice/
├── Core/                    # Core components and utilities
│   ├── LoggerConfig.cs      # Serilog configuration
│   └── ConfigurationHelper.cs # Configuration management
├── Business/                # Business logic and Page Objects
├── Tests/                   # Test cases
│   └── UnitTest1.cs
└── appsettings*.json        # Environment-specific configuration files
```

### Framework Layers

#### **Core Layer** 🔧
Contains the fundamental utilities and configurations of the framework:

- **`LoggerConfig`**: Provides methods to create and configure Serilog loggers
  - `CreateLogger()`: Standard logger with customizable configuration
  - `CreateDebugLogger()`: Logger with Debug level for development
  - `CreateTestLogger()`: Logger optimized for testing
  - `CreateLoggerFromConfiguration()`: Logger based on appsettings.json

- **`ConfigurationHelper`**: Facilitates access to configuration
  - `BuildConfiguration()`: Builds configuration from appsettings
  - `GetValue<T>()`: Gets typed configuration values
  - `GetSection()`: Accesses complete configuration sections

#### **Business Layer** 📄
Intended to contain:
- Page Objects (design patterns for web pages)
- Business helpers
- Reusable UI components

#### **Tests Layer** ✅
Contains test cases organized with NUnit:
- Unit tests
- Integration tests
- End-to-end tests

## 📦 Libraries and Dependencies

### Testing Framework

| Library | Version | Purpose |
|---------|---------|---------|
| **NUnit** | 4.3.2 | Main testing framework for .NET |
| **NUnit.Analyzers** | 4.7.0 | Static analyzers for best practices |
| **NUnit3TestAdapter** | 5.0.0 | Adapter to run NUnit tests |
| **Microsoft.NET.Test.Sdk** | 17.14.0 | Microsoft testing SDK |
| **coverlet.collector** | 6.0.4 | Code coverage collection |

### Web Automation

| Library | Version | Purpose |
|---------|---------|---------|
| **Selenium.WebDriver** | 4.38.0 | Browser automation API |
| **Selenium.Support** | 4.38.0 | Selenium support classes and utilities |
| **Selenium.WebDriver.MSEdgeDriver** | 141.0.3537.71 | Driver for Microsoft Edge |

### Logging

| Library | Version | Purpose |
|---------|---------|---------|
| **Serilog** | 4.3.0 | Structured logging framework |
| **Serilog.Sinks.Console** | 6.1.1 | Console log output |
| **Serilog.Sinks.File** | 6.0.0 | File log output |
| **Serilog.Enrichers.Environment** | 3.0.1 | Environment information enrichment |
| **Serilog.Enrichers.Thread** | 4.0.0 | Thread information enrichment |
| **Serilog.Settings.Configuration** | 9.0.0 | Serilog configuration from appsettings.json |

### Configuration

| Library | Version | Purpose |
|---------|---------|---------|
| **Microsoft.Extensions.Configuration** | 10.0.0 | .NET configuration system |
| **Microsoft.Extensions.Configuration.Json** | 10.0.0 | JSON configuration provider |
| **Microsoft.Extensions.Configuration.EnvironmentVariables** | 10.0.0 | Environment variables provider |

## 📁 Project Structure

```
Novice/
│
├── 📂 Core/                          # Framework core
│   ├── LoggerConfig.cs               # Serilog configuration
│   └── ConfigurationHelper.cs        # Configuration helper
│
├── 📂 Business/                      # Business logic
│   └── (Page Objects and Helpers)
│
├── 📂 Tests/                         # Test cases
│   └── UnitTest1.cs                  # Test example
│
├── 📄 appsettings.json               # Base configuration
├── 📄 appsettings.Test.json          # Test configuration
├── 📄 appsettings.Development.json   # Development configuration
├── 📄 Novice.csproj                  # Project file
└── 📄 README.md                      # This file
```

## ⚙️ Configuration

The framework uses `appsettings.json` files to manage environment-specific configuration.

### Configuration Sections

#### **Serilog** - Logging System
```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      { "Name": "Console" },
      { "Name": "File", "Args": { "path": "logs/novice-.log" } }
    ]
  }
}
```

#### **Selenium** - Browser Configuration
```json
{
  "Selenium": {
    "Browser": "Edge",
    "ImplicitWait": 10,
    "PageLoadTimeout": 30,
    "Headless": false,
    "WindowSize": {
      "Width": 1920,
      "Height": 1080
    }
  }
}
```

#### **TestSettings** - Test Configuration
```json
{
  "TestSettings": {
    "BaseUrl": "https://example.com",
    "DefaultTimeout": 30,
    "ScreenshotOnFailure": true,
    "ScreenshotPath": "screenshots"
  }
}
```

## 🚀 Installation

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Microsoft Edge (or modify configuration to use another browser)

### Installation Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/fbombi13/AutomationAcademy-Dotnet-TAF.git
   cd AutomationAcademy-Dotnet-TAF/Novice
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run tests**
   ```bash
   dotnet test
   ```

## 💡 Basic Usage

### Create a Simple Test

```csharp
using NUnit.Framework;
using Novice.Core;
using Serilog;

namespace Novice.Tests;

public class MyTests
{
    private ILogger _logger;

    [SetUp]
    public void Setup()
    {
        // Create logger from configuration
        _logger = LoggerConfig.CreateLoggerFromConfiguration("Test");
        _logger.Information("Starting test setup");
    }

    [Test]
    public void MyFirstTest()
    {
        _logger.Information("Running my first test");
        
        // Your test code here
        Assert.Pass();
    }

    [TearDown]
    public void TearDown()
    {
        _logger.Information("Finishing test");
    }
}
```

### Access Configuration

```csharp
using Novice.Core;
using Microsoft.Extensions.Configuration;

// Get complete configuration
var config = ConfigurationHelper.BuildConfiguration("Test");

// Read specific values
string browser = config["Selenium:Browser"];
int timeout = config.GetValue<int>("Selenium:PageLoadTimeout");
bool headless = config.GetValue<bool>("Selenium:Headless");

// Use helper for direct values
string baseUrl = ConfigurationHelper.GetValue(
    "TestSettings:BaseUrl", 
    "https://default.com", 
    "Test"
);
```

## 📝 Logging

The framework uses **Serilog** for structured and flexible logging.

### Log Levels

- **Verbose**: Very detailed information
- **Debug**: Debug information
- **Information**: General informational messages
- **Warning**: Warnings
- **Error**: Errors
- **Fatal**: Critical errors

### Usage Example

```csharp
_logger.Debug("Variable value: {Variable}", myVariable);
_logger.Information("Test started at {Url}", url);
_logger.Warning("Element not found: {Selector}", selector);
_logger.Error(ex, "Error executing action");
```

### Log Outputs

- **Console**: Simplified format for development
- **File**: Detailed logs with daily rotation
  - Test: `logs/test/novice-test-YYYYMMDD.log`
  - Development: `logs/dev/novice-dev-YYYYMMDD.log`
  - Production: `logs/novice-YYYYMMDD.log`

## 🌍 Environments

The framework supports multiple execution environments:

### **Test** (Automated Testing)
- Logging: `Debug`
- Browser: Headless (no UI)
- Timeouts: Reduced (20s)
- Log retention: 7 days

### **Development** (Development)
- Logging: `Debug`
- Browser: Visible (with UI)
- Timeouts: Standard (30s)
- Log retention: 14 days

### **Production** (Production)
- Logging: `Information`
- Browser: Headless
- Timeouts: Standard (30s)
- Log retention: 30 days

### Switch Environments

```csharp
// Use Test environment
var logger = LoggerConfig.CreateLoggerFromConfiguration("Test");

// Use Development environment
var logger = LoggerConfig.CreateLoggerFromConfiguration("Development");
```

## 🛠️ Useful Commands

```bash
# Clean build artifacts
dotnet clean

# Build the project
dotnet build

# Run all tests
dotnet test

# Run tests with detailed logs
dotnet test --logger "console;verbosity=detailed"

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"
```

## 📊 Key Features

✅ **Modern Framework**: Based on .NET 10  
✅ **Structured Logging**: Serilog with multiple outputs  
✅ **Flexible Configuration**: Environment-specific appsettings.json  
✅ **Web Automation**: Selenium WebDriver 4.x  
✅ **Robust Testing**: NUnit with analyzers  
✅ **Clean Architecture**: Layer separation  
✅ **Type-Safe**: Strongly typed  
✅ **Extensible**: Easy to extend and customize  

## 🔜 Next Steps

1. Implement Page Objects in the `Business` layer
2. Add more test cases
3. Configure CI/CD
4. Implement test reports
5. Add support for multiple browsers
6. Implement automatic screenshot capture

## � Contributing

Contributions are welcome! Please feel free to submit a Pull Request. For major changes, please open an issue first to discuss what you would like to change.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## �📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

**Built with ❤️ using .NET 10**
