FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Shared/Shared.Web/Shared.Web.csproj", "src/Shared/Shared.Web/"]
COPY ["src/FinanceService/FinanceService.Api/FinanceService.Api.csproj", "src/FinanceService/FinanceService.Api/"]
COPY ["src/FinanceService/FinanceService.Application/FinanceService.Application.csproj", "src/FinanceService/FinanceService.Application/"]
COPY ["src/FinanceService/FinanceService.Domain/FinanceService.Domain.csproj", "src/FinanceService/FinanceService.Domain/"]
COPY ["src/FinanceService/FinanceService.Infrastructure/FinanceService.Infrastructure.csproj", "src/FinanceService/FinanceService.Infrastructure/"]
RUN dotnet restore "src/FinanceService/FinanceService.Api/FinanceService.Api.csproj"
COPY . .
WORKDIR /src/src/FinanceService/FinanceService.Api
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FinanceService.Api.dll"]
