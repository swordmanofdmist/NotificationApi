# NotificationApi

An ASP.NET Core Web API developed as part of my .NET engineering practice.

## Overview

This project demonstrates dependency injection, interfaces, and service lifetimes in ASP.NET Core.

The application exposes an HTTP endpoint that triggers multiple notification services through a common interface.

## Technologies

- C#
- ASP.NET Core Web API
- .NET
- Built-in Dependency Injection

## Features

- REST API endpoint for sending notifications
- Email and push notification simulations
- Constructor injection
- Multiple implementations of `INotificationService`
- Scoped service registration

## Running the Project

1. Clone the repository.
2. Open the project folder in a terminal.
3. Run:

   ```bash
   dotnet restore
   dotnet run
   ```

4. Use the local URL displayed in the terminal.

## Example Request

**POST** `/api/notifications`

Content-Type: `application/json`

Request body:

```json
"Your transaction was successful!"
```

Expected console output:

```text
EMAIL: Your transaction was successful!
PUSH: Your transaction was successful!
```

## Learning Objectives

This project helped me practice:

- Using interfaces to reduce tight coupling
- Understanding dependency injection
- Registering scoped services
- Resolving multiple implementations with `IEnumerable<INotificationService>`
- Testing ASP.NET Core API endpoints

## Notes

Notification delivery is simulated using console output. No actual emails or push notifications are sent.