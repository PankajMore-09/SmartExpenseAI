# SmartExpenseAI

**SmartExpenseAI** is an AI-powered personal expense management application designed to help users track expenses, organize spending, and gain better insights into their financial habits.

The project is being developed as a full-stack application using modern .NET technologies, Clean Architecture, SQL Server, Angular, and AI integration.

## Project Goals

- Manage income and expenses.
- Organize transactions using categories.
- Track budgets and spending.
- Generate meaningful expense insights using AI.
- Provide an intuitive dashboard.
- Deploy the application to Microsoft Azure.

## Technology Stack

| Area                       | Technology                  |
| -------------------------- | --------------------------- |
| Backend                    | ASP.NET Core Web API        |
| Framework                  | .NET 10                     |
| Language                   | C#                          |
| Architecture               | Clean Architecture          |
| ORM                        | Entity Framework Core       |
| Database                   | SQL Server                  |
| API Documentation          | Swagger / OpenAPI           |
| Frontend (planned)         | Angular                     |
| AI Integration (planned)   | AI-powered expense insights |
| Cloud Deployment (planned) | Microsoft Azure             |

## Solution Structure

```text
SmartExpenseAI/
│
├── SmartExpenseAI.API/
│   ├── Controllers/
│   ├── Program.cs
│   └── appsettings.json
│
├── SmartExpenseAI.Application/
│   ├── DTO/
│   └── Interface/
│
├── SmartExpenseAI.Domain/
│   ├── Common/
│   ├── Entities/
│   └── Enum/
│
├── SmartExpenseAI.Infrastructure/
│   ├── Data/
│   └── Repositories/
│
└── README.md
```

## Architecture

The application follows Clean Architecture principles:

- **Domain:** Contains core entities, enums, and business concepts.
- **Application:** Contains application contracts, DTOs, and interfaces.
- **Infrastructure:** Handles database access, Entity Framework Core, and repository implementations.
- **API:** Exposes REST endpoints through ASP.NET Core controllers.

## Implemented Features

- [x] Clean Architecture solution setup.
- [x] Domain entities and enums.
- [x] SQL Server database configuration.
- [x] Entity Framework Core integration.
- [x] Initial database migration.
- [x] Development user seeding.
- [x] Category repository and interface.
- [x] Category CRUD REST APIs.
- [x] Swagger API documentation and testing.


- [x] Transaction entity and DTOs.
- [x] Transaction repository and interface.
- [x] Transaction CRUD REST APIs.
- [x] Transaction ownership validation.
- [x] Category ownership validation.
- [x] Transaction API testing using Swagger.
- [x] Invalid amount and category validation.

## Planned Features

- [ ] Transaction management APIs.
- [ ] User registration and authentication using JWT.
- [ ] Budget management.
- [ ] Angular frontend and dashboard.
- [ ] AI-powered expense analysis and insights.
- [ ] Unit and integration testing.
- [ ] Azure deployment.

## Prerequisites

Install the following tools:

- .NET 10 SDK
- Visual Studio 2022 or later
- SQL Server Developer Edition or another supported SQL Server instance
- SQL Server Management Studio
- Git

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/YOUR_USERNAME/SmartExpenseAI.git
cd SmartExpenseAI
```

### 2. Configure the database

Configure the `DefaultConnection` connection string for your local SQL Server instance.

For local development, use ASP.NET Core User Secrets rather than committing your database credentials.

From the solution root:

```bash
dotnet user-secrets init --project SmartExpenseAI.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_SQL_SERVER_CONNECTION_STRING" --project SmartExpenseAI.API
```

### 3. Apply database migrations

```bash
dotnet ef database update --project SmartExpenseAI.Infrastructure --startup-project SmartExpenseAI.API
```

### 4. Run the application

```bash
dotnet run --project SmartExpenseAI.API
```

Open the Swagger URL displayed in the application console to explore and test the APIs. In Development, the Swagger interface is available at `/swagger`.

## Development Status

This project is under active development. Backend foundation and Category CRUD APIs have been implemented. Additional modules, frontend development, AI integration, testing, and cloud deployment are planned.

## Author

Developed as a hands-on .NET full-stack and AI integration portfolio project.
