# TaskQueueApi

[![CI/CD Pipeline](https://github.com/<OWNER>/<REPOSITORY>/actions/workflows/ci.yml/badge.svg)](https://github.com/<OWNER>/<REPOSITORY>/actions/workflows/ci.yml)

TaskQueueApi is a lightweight, high-performance in-memory task queue Web API built with **ASP.NET Core (.NET 8)**. The project is designed to demonstrate clean architecture patterns, robust unit testing, Docker containerization, and automated GitHub Actions CI/CD workflows.

---

## Tech Stack
- **Web API Core**: ASP.NET Core Minimal APIs (.NET 8)
- **Unit Testing**: xUnit, .NET Test SDK
- **Containerization**: Docker (Multi-stage build)
- **CI/CD**: GitHub Actions, GitHub Container Registry (GHCR)

---

## Architecture Diagram

```text
                     +---------------------------------------+
                     |                Client                 |
                     |  (Curl / Postman / Frontend App)      |
                     +-------------------+-------------------+
                                         |
                                  HTTP Requests
                                         |
                                         v
                     +---------------------------------------+
                     |             TaskQueueApi              |
                     |         (ASP.NET Core Web API)        |
                     |                                       |
                     |   +-------------------------------+   |
                     |   |        Minimal APIs           |   |
                     |   | (MapPost, MapGet, MapPatch)   |   |
                     |   +---------------+---------------+   |
                     |                   |                   |
                     |            ITaskRepository            |
                     |                   |                   |
                     |   +---------------+---------------+   |
                     |   |   InMemoryTaskRepository      |   |
                     |   | (ConcurrentDictionary Store)  |   |
                     |   +-------------------------------+   |
                     +---------------------------------------+
```

---

## API Endpoints

| Method | Endpoint | Description | Request Body | Response Status |
| :--- | :--- | :--- | :--- | :--- |
| **POST** | `/tasks` | Create a new task | `{ "title": "string" }` | `201 Created` |
| **GET** | `/tasks` | List all tasks | None | `200 OK` |
| **GET** | `/tasks/{id}` | Get task by ID | None | `200 OK` / `404 Not Found` |
| **PATCH**| `/tasks/{id}/complete` | Mark task as completed | None | `200 OK` / `404 Not Found` |
| **DELETE**| `/tasks/{id}` | Delete task | None | `204 No Content` / `404 Not Found` |

---

## Run Locally

### Option 1: Run with dotnet CLI
Prerequisites: [.NET 8 SDK or .NET 9 SDK](https://dotnet.microsoft.com/download)

1. Build the solution:
   ```bash
   dotnet build
   ```

2. Run the tests:
   ```bash
   dotnet test
   ```

3. Start the Web API:
   ```bash
   dotnet run --project TaskQueueApi/TaskQueueApi.csproj
   ```
   The application will start and listen on HTTP/HTTPS ports (typically `http://localhost:5000` or check output logs).

### Option 2: Run with Docker
Prerequisites: [Docker Desktop](https://www.docker.com/products/docker-desktop/)

1. Build the Docker image:
   ```bash
   docker build -t taskqueueapi:latest .
   ```

2. Run the Docker container exposing port `8080`:
   ```bash
   docker run -d -p 8080:8080 --name task-queue-app taskqueueapi:latest
   ```

3. Test the endpoints:
   ```bash
   curl -X POST http://localhost:8080/tasks \
     -H "Content-Type: application/json" \
     -d '{"title": "Verify Docker Container Setup"}'
   ```

---

## CI/CD Pipeline Workflow

The GitHub Actions workflow is defined in [.github/workflows/ci.yml](.github/workflows/ci.yml) and performs the following automation:

1. **Triggering**: Runs on every `push` and `pull_request` target to the `main` branch.
2. **Build and Test**:
   - Checks out the code.
   - Sets up the .NET 8 SDK environment.
   - Restores Nuget dependencies, builds the solution, and runs all 10 xUnit tests. If any tests fail, the workflow immediately fails.
3. **Docker Build**:
   - Configures Buildx.
   - Builds the Docker image.
4. **Publish to GHCR**:
   - On a direct `push` to `main` only, it signs into the GitHub Container Registry (`ghcr.io`) using the system-provided `GITHUB_TOKEN`.
   - Pushes the image tagged with the commit SHA and `latest` tag.

> **Note**: Update `<OWNER>` and `<REPOSITORY>` in the workflow status badge URL at the top of this file to display your repository's actual build status.
