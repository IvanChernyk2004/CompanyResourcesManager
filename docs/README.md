# Company Resources Manager

## Project description

Company Resources Manager is an application for managing company devices and resources. It consists of several modules that communicate with each other and support real-time updates.

## Main features

- User registration and login.
- JWT authentication and role-based authorization.
- Device management: adding, displaying, searching, editing and deleting devices.
- Real-time updates using SignalR.
- Message exchange through RabbitMQ.
- Basic synchronization conflict detection.

## Technologies

- C# and .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- JWT
- SignalR
- RabbitMQ
- xUnit
- GitHub Actions

## Project structure

- `CompanyResourcesManager` — backend API and data access.
- `CompanyResourcesManager.Sync` — synchronization and messaging components.
- `CompanyResourcesManager.UI` — web user interface.
- `CompanyResourcesManager.Tests` — automated unit tests.
- `docs` — project documentation.

## Author

University project.