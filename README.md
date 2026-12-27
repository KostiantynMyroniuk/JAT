# JAT

Job Application Tracker with Azure Service Bus and Outbox/Inbox.

## Tech Stack

- .NET 10
- ASP.NET Core Minimal API
- Entity Framework Core
- Microsoft SQL Server
- Model Context Protocol SDK
- Azure Service Bus
- Azure Blob
- Microsoft Entra External ID
- Docker

## Features

- Auth through Microsoft Entra External ID with Google
- Track job applications, interviews and salary ranges
- Store recruiter contact details
- Manage application tags, files
- Look for all records statistics
- Swagger UI API documentation
- Health checks for monitoring
- Emails on events

## Quick Start

1. Create environment file:
```bash
cp .env.example .env
```

2. Start database and application:
```bash
docker compose up -d
```

## Endpoints

- Swagger UI: http://localhost:8080/swagger
- MCP Server: http://localhost:8080/mcp
- Health Live: http://localhost:8080/health/live
- Health Ready: http://localhost:8080/health/ready
