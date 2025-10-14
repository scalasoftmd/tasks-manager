# TasksManager.BlazorApp Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["TasksManager.BlazorApp/TasksManager.BlazorApp.csproj", "TasksManager.BlazorApp/"]
COPY ["TasksManager.Domain/TasksManager.Domain.csproj", "TasksManager.Domain/"]
COPY ["TasksManager.Infrastructure/TasksManager.Infrastructure.csproj", "TasksManager.Infrastructure/"]
RUN dotnet restore "TasksManager.BlazorApp/TasksManager.BlazorApp.csproj"
COPY . .
WORKDIR "/src/TasksManager.BlazorApp"
RUN dotnet build "TasksManager.BlazorApp.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TasksManager.BlazorApp.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TasksManager.BlazorApp.dll"]
