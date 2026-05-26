# Currency Exchange

Тестовое задание на .NET 8. Микросервисы (UserService, FinanceService, ApiGateway на YARP) + фоновый воркер, который раз в час тянет курсы с XML ЦБ и пишет их в PostgreSQL. Пользователь регистрируется со списком избранных валют, логинится, получает пару JWT (access 15 мин + refresh 7 дней) и через gateway запрашивает `GET /api/rates` — курсы возвращаются только по своим избранным, `userId` берётся из токена. Logout настоящий: access кладётся в blacklist по `jti`, refresh отзывается. Внутри — Clean Architecture + CQRS (MediatR, FluentValidation), миграции на FluentMigrator, Polly в воркере, rate limit и health checks на gateway, ProblemDetails на ошибки. Тесты — xUnit на хендлеры и интеграционные через Testcontainers (поднимают реальный Postgres).

## Запуск

```powershell
docker compose up --build
```

- Gateway — http://localhost:5000
- UserService Swagger — http://localhost:5001/swagger
- FinanceService Swagger — http://localhost:5002/swagger

Дальше: `POST /api/auth/register` → `POST /api/auth/login` → `GET /api/rates` с `Authorization: Bearer <accessToken>`.

## Тесты

```powershell
dotnet test                                                   
dotnet test --filter "FullyQualifiedName!~IntegrationTests"   
```