FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/DbMigration/DbMigration.csproj", "src/DbMigration/"]
RUN dotnet restore "src/DbMigration/DbMigration.csproj"
COPY . .
WORKDIR /src/src/DbMigration
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DbMigration.dll"]
