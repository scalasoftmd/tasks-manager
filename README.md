# TasksManager

## Setup Instructions

1. **Database**: Configure your PostgreSQL or MSSQL connection string in `appsettings.json` for both API and Infrastructure projects.
2. **Migrations**: Run EF Core migrations to create the database schema.
3. **Run the Solution**: Start both `TasksManager.Api` and `TasksManager.BlazorApp` projects.
4. **API Docs**: Access Swagger UI at `/swagger` in the API project.

## Architecture Explanation

- **Blazor Web App**: Uses per-page `@rendermode` for interactive server-side rendering. UI communicates with services via DI, not HTTP.
- **Domain Layer**: Contains `TaskItem` entity and service/repository interfaces.
- **Infrastructure Layer**: Implements EF Core data access, repositories, and services. Registered via DI.
- **API**: Exposes read-only endpoints for external systems. Not used by the Blazor UI.
- **Tests**: Unit tests for repository and service logic.

## Render Mode Reasoning

- `@rendermode InteractiveServer` is used for pages requiring interactivity and real-time updates, leveraging SignalR for efficient server communication.


## Docker Configuration

This solution is fully containerized. You can build and run the entire stack (API, Blazor app, and PostgreSQL database) using Docker and Docker Compose.

### Build and Run

1. **Build and start all services:**
   ```sh
   docker-compose up --build
   ```

2. **Access the apps:**
   - Blazor Web App: http://localhost:5000
   - API (Swagger): http://localhost:5287
   - PostgreSQL: localhost:5432 (user: tasks, password: tasks, db: tasksdb)

### Project Dockerfiles

- `TasksManager.Api/Dockerfile` and `TasksManager.BlazorApp/Dockerfile` use multi-stage builds for efficient images.

### Environment Variables

- API connects to the database using `ConnectionStrings__DefaultConnection` (see `docker-compose.yml`).
- Blazor app can use `ApiBaseUrl` if needed for configuration.

### Stopping and Cleaning Up

To stop and remove containers, networks, and volumes:
```sh
docker-compose down -v
```

---

For more details, see comments in each project and code files.