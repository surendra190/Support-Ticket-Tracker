# Support Ticket Tracker

A full-stack web application for managing and tracking support tickets. The application provides a centralized interface for creating, updating, assigning, searching, and monitoring support tickets, with secure authentication and a RESTful backend API.

## 1. Technology Stack

### Frontend

- **React.js** – Component-based UI development.
- **TypeScript** – Static typing and improved maintainability.
- **Vite** – Fast development server and frontend build tooling.
- **Axios** – HTTP communication with the backend API.
- **Lucide React** – UI icons.

### Backend

- **ASP.NET Core 10 Web API** – RESTful API development.
- **C#** – Backend programming language.
- **Entity Framework Core 10** – ORM for database operations.
- **JWT Authentication** – Token-based authentication.
- **HttpOnly Cookies** – Secure client-side authentication token handling.
- **Dependency Injection** – Separation of responsibilities and testability.

### Database and Infrastructure

- **Microsoft SQL Server 2022** – Relational database.
- **Docker Compose** – Local SQL Server container management.
- **EF Core Migrations** – Database schema versioning.

### Testing

- **xUnit** – Backend unit and integration testing.

## 2. Architecture

The application follows a layered architecture to separate API endpoints, business logic, and data access.

```text
support-ticket-tracker/
│
├── backend/
│   ├── SupportTicket.Api/
│   │   ├── Controllers/
│   │   ├── DTOs/
│   │   ├── Models/
│   │   ├── Data/
│   │   ├── Repositories/
│   │   ├── Services/
│   │   ├── Migrations/
│   │   ├── Properties/
│   │   ├── Program.cs
│   │   └── appsettings.json
│   │
│   └── SupportTicket.Tests/
│
├── frontend/
│   ├── src/
│   │   ├── components/
│   │   ├── pages/
│   │   ├── services/
│   │   ├── contexts/
│   │   └── models/
│   ├── .env.development
│   └── package.json
│
├── docker-compose.yml
├── .env.example
├── .gitignore
└── README.md
```

_Note: This represents the logical project structure; folder names may vary slightly in the current implementation._

## 3. Features

- User authentication and protected application access.
- Support ticket creation.
- View and manage support tickets.
- Update ticket information.
- Delete tickets.
- Ticket status management.
- Ticket priority management.
- Search and filter tickets.
- Ticket summary/dashboard statistics.
- RESTful API integration.
- SQL Server database persistence.

### Ticket Status

- Open
- In Progress
- Resolved
- Closed

### Ticket Priority

- Low
- Medium
- High
- Critical

## 4. Prerequisites

Install the following before running the project:

| Software       | Version                           |
| -------------- | --------------------------------- |
| Node.js        | 20+ recommended                   |
| npm            | Compatible with installed Node.js |
| .NET SDK       | 10.0                              |
| Docker Desktop | Latest                            |
| SQL Server     | 2022 (Docker image)               |
| Git            | Latest                            |

Verify installations:

```bash
node --version
npm --version
dotnet --version
docker --version
docker compose version
```

## 5. Project Setup

### Step 1: Clone the repository

```bash
git clone <YOUR_REPOSITORY_URL>
cd support-ticket-tracker
```

### Step 2: Configure environment variables

Create a `.env` file in the project root using `.env.example` as a reference.

Example:

```env
MSSQL_SA_PASSWORD=YourStrongPassword123!
```

Use a strong password and never commit the actual `.env` file to Git.

### Step 3: Start SQL Server using Docker

From the project root:

```bash
docker compose up -d sqlserver
```

Check the container:

```bash
docker compose ps
```

The SQL Server container is configured to expose port `1433`.

### Step 4: Configure the backend

Navigate to the backend:

```bash
cd backend
```

Configure the database connection string using the appropriate Development configuration or .NET User Secrets.

Example connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=SupportTicketDb;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True"
  }
}
```

Use the connection string key expected by the application's DbContext registration.

For sensitive configuration, prefer .NET User Secrets during local development rather than committing passwords to `appsettings.json`.

### Step 5: Apply database migrations

From the backend directory:

```powershell
dotnet ef database update --project .\SupportTicket.Api\SupportTicket.Api.csproj --startup-project .\SupportTicket.Api\SupportTicket.Api.csproj
```

If the EF Core CLI is not installed:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.0
```

### Step 6: Run the backend API

```powershell
dotnet run --project SupportTicket.Api/SupportTicket.Api.csproj
```

The development HTTP API is configured at:

```text
http://localhost:5286
```

API base URL:

```text
http://localhost:5286/api
```

### Step 7: Configure and run the frontend

Open another terminal:

```bash
cd frontend
```

Install dependencies:

```bash
npm install
```

Create `.env.development`:

```env
VITE_API_BASE_URL=http://localhost:5286/api
```

Start the React development server:

```bash
npm run dev
```

Frontend URL:

```text
http://localhost:5173
```

The Axios client should use `withCredentials: true` when authentication is implemented through HttpOnly cookies.

## 6. Running Tests

### Backend tests

From the project root:

```bash
dotnet test
```

Or navigate to the backend:

```bash
cd backend
dotnet test
```

### Frontend build verification

```bash
cd frontend
npm run build
```

## 7. Technology Choices – Why?

### React + TypeScript

React provides reusable UI components and a flexible component-based architecture. TypeScript helps identify type-related errors during development and makes larger applications easier to maintain.

### ASP.NET Core 10

ASP.NET Core provides a high-performance framework for developing REST APIs. Its built-in dependency injection, middleware pipeline, authentication support, and configuration system make it suitable for enterprise applications.

### Entity Framework Core

EF Core simplifies database access through strongly typed entities and LINQ queries. Migrations provide a structured way to evolve the database schema.

### SQL Server

SQL Server provides relational data storage, transactional consistency, constraints, and indexing capabilities, which are important for a ticket management application.

### Docker Compose

Docker Compose makes local database setup repeatable and reduces dependency on manually installing SQL Server on every development machine.

### JWT Authentication with HttpOnly Cookies

JWT provides a standard mechanism for authenticated API requests. HttpOnly cookies help protect authentication tokens from direct JavaScript access, reducing exposure to token theft through XSS attacks.

## 8. Assumptions and Design Decisions

1. The application is designed primarily for support ticket management rather than a complete enterprise IT service management platform.
2. SQL Server is the primary database.
3. The frontend and backend run as separate applications during development.
4. The frontend communicates with the backend through REST APIs.
5. Ticket statuses and priorities use predefined values.
6. Authentication is handled by the backend, with the browser sending credentials through cookies.
7. CORS is configured to allow the local React development origin.
8. Docker is used for local database infrastructure.
9. The application currently targets a local development environment; production deployment configuration is separate.

## 9. What I Would Improve With More Time

### Security

- Implement comprehensive role-based authorization (Admin, Agent, Customer).
- Add refresh-token rotation and revocation.
- Strengthen cookie configuration with HttpOnly, Secure, and appropriate SameSite settings.
- Add rate limiting and account lockout protection.
- Implement comprehensive input validation and security logging.
- Add CSRF protection where required by the cookie authentication design.

### Performance and Scalability

- Introduce pagination and optimized database queries for large ticket datasets.
- Add appropriate database indexes.
- Implement caching for frequently accessed dashboard statistics.
- Optimize frontend rendering and API request handling.
- Introduce structured logging and application monitoring.

### Code Quality

- Expand unit and integration test coverage.
- Add frontend component and service tests.
- Improve centralized exception handling and API error responses.
- Introduce automated code quality checks.

### Infrastructure and Deployment

- Containerize the backend and frontend.
- Add GitHub Actions CI/CD pipelines.
- Deploy the application to a cloud platform.
- Introduce centralized secrets management.
- Configure production HTTPS and environment-specific settings.
- Add health checks and monitoring.

### Additional Features

- Ticket assignment and ownership management.
- Ticket comments and activity history.
- File attachments.
- Email notifications.
- Advanced filtering and reporting.
- Audit trails for ticket changes.

## 10. Deployment

**Deployment status:** Not yet deployed.

**Local development URLs:**

| Component        | URL                   |
| ---------------- | --------------------- |
| React Frontend   | http://localhost:5173 |
| ASP.NET Core API | http://localhost:5286 |
| SQL Server       | localhost:1433        |

**Live Application URL:** Not available yet.

## 11. License

This project is currently intended for learning, development, and demonstration purposes. Add an appropriate open-source license before distributing it publicly.
