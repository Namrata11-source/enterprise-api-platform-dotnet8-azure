# enterprise-api-platform-dotnet8-azure
Production-ready .NET 8 API platform with JWT auth, API versioning, Redis caching, Azure Service Bus integration, React admin UI, Docker, and GitHub Actions CI/CD.

# Enterprise API Platform (.NET 8 + Azure)

Production-ready backend platform demonstrating modern enterprise development practices.

## Features

- JWT Authentication
- API Versioning
- Redis Caching
- Azure Service Bus Integration
- React Admin Dashboard
- Docker & Docker Compose
- GitHub Actions CI/CD
- Swagger/OpenAPI

## Run

```bash
docker compose up --build
```

API: http://localhost:8080/swagger

## Architecture 

Client → API Gateway → Services → Redis → Azure Service Bus