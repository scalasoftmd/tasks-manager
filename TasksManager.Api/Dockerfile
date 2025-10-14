# TasksManager.Api Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["TasksManager.Api/TasksManager.Api.csproj", "TasksManager.Api/"]
COPY ["TasksManager.Domain/TasksManager.Domain.csproj", "TasksManager.Domain/"]
COPY ["TasksManager.Infrastructure/TasksManager.Infrastructure.csproj", "TasksManager.Infrastructure/"]
RUN dotnet restore "TasksManager.Api/TasksManager.Api.csproj"
COPY . .
WORKDIR "/src/TasksManager.Api"
RUN dotnet build "TasksManager.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TasksManager.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TasksManager.Api.dll"]
