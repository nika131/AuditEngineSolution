# AuditEngineSolution

A Windows Service-based audit engine built with C# and WCF (Windows Communication Foundation) for logging application events and generating reports asynchronously.

## Overview

AuditEngineSolution is a distributed audit system that consists of three main components:
- **AuditEngine.Host** - Windows Service that hosts the audit service
- **AuditEngine.Contracts** - Defines service contracts and business logic
- **AuditEngine.Client** - Console application that consumes the audit service

## Architecture

### Components

1. **AuditEngine.Host**
   - Windows Service executable that runs the audit engine
   - Uses WCF ServiceHost to expose the IAuditService contract
   - Automatic startup configuration via ProjectInstaller
   - Service Name: `AuditEngineService`

2. **AuditEngine.Contracts**
   - Defines `IAuditService` interface with WCF attributes
   - Implements `AuditService` class with core functionality
   - Operations:
     - `LogEventAsync()` - Logs application events to Windows Event Log
     - `GenerateHeavyReportAsync()` - Generates asynchronous reports by department

3. **AuditEngine.Client**
   - Console application demonstrating async service consumption
   - Connects via TCP binding to localhost:9000
   - Demonstrates parallel async operations and proper resource cleanup

## Key Features

- **Asynchronous Operations** - All service methods use async/await patterns
- **WCF Integration** - ServiceContract and OperationContract attributes for distributed communication
- **Windows Event Logging** - Audit events logged to Application Event Log
- **Windows Service** - Runs as LocalSystem service with automatic startup
- **Async Client Handling** - Client application remains responsive while waiting for long-running operations

## Usage

1. Install the Windows Service by running the installer
2. Start the AuditEngineService
3. Run the client application to send log events and generate reports

## Technology Stack

- C# .NET Framework
- Windows Communication Foundation (WCF)
- Windows Service API
- Event Log API
