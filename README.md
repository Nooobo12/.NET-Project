# Full Distributed Microservices Project

## Stack
- ASP.NET Core 8
- PostgreSQL
- Redis
- RabbitMQ
- MassTransit
- YARP API Gateway
- Docker Compose
- JWT Authentication
- xUnit + Moq

## Install

### Required Software
1. .NET 8 SDK
2. Docker Desktop
3. Visual Studio 2022 OR VS Code

## Run

```bash
docker-compose up --build
```

## Services

| Service | Port |
|---|---|
| Gateway | 8080 |
| Catalog | 5001 |
| Ordering | 5002 |
| Identity | 5003 |

## RabbitMQ
http://localhost:15672

guest / guest

## Swagger
- http://localhost:5001/swagger
- http://localhost:5002/swagger
- http://localhost:5003/swagger

## Fixed build note
Each service now includes its own `.csproj` file. Dockerfiles restore and publish the explicit project file, for example `CatalogService.csproj`. The gateway is also a real ASP.NET Core YARP project with `Gateway.csproj` and `Program.cs`.

Gateway routes:
- http://localhost:8080/catalog/api/products
- http://localhost:8080/ordering/api/orders
- http://localhost:8080/identity/api/auth/login
