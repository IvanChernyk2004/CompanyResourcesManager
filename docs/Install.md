# Installation and Run Instructions

## Requirements

Before running the application, make sure the following software is installed:

- Windows 10 or later.
- Visual Studio 2022.
- .NET 9 SDK.
- RabbitMQ Server.
- Erlang/OTP (required by RabbitMQ).

## 1. Get the project

Clone the repository:

```powershell
git clone https://github.com/IvanChernyk2004/CompanyResourcesManager.git
cd CompanyResourcesManager
```

Open `CompanyResourcesManager.sln` in Visual Studio 2022.

## 2. Restore dependencies

Open a terminal in the solution directory and run:

```powershell
dotnet restore CompanyResourcesManager.sln
```

## 3. Configure the application

The API uses SQLite for data storage.

Configure the JWT signing key using .NET User Secrets. Do not store the signing key in the repository.

The application also requires a running RabbitMQ server with the AMQP service available on port `5672`.

## 4. Start the backend API

In the solution directory, run:

```powershell
dotnet run --project CompanyResourcesManager
```

The API is available at:

`http://localhost:5086`

Swagger documentation:

`http://localhost:5086/swagger`

## 5. Start the web interface

Open a second terminal and run:

```powershell
dotnet run --project CompanyResourcesManager.UI
```

The web interface is available at:

`https://localhost:7265`

## 6. Run automated tests

From the solution directory, execute:

```powershell
dotnet test CompanyResourcesManager.sln --configuration Release
```

## Notes

- RabbitMQ must be running before using messaging and synchronization features.
- The API and web interface should be started in separate terminal windows.
- The JWT signing key must be configured locally and must not be committed to Git.