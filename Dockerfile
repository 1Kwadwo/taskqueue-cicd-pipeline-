# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files
COPY TaskQueueApi.sln ./
COPY TaskQueueApi/TaskQueueApi.csproj TaskQueueApi/
COPY TaskQueueApi.Tests/TaskQueueApi.Tests.csproj TaskQueueApi.Tests/

# Restore dependencies
RUN dotnet restore

# Copy all source files
COPY TaskQueueApi/ TaskQueueApi/
COPY TaskQueueApi.Tests/ TaskQueueApi.Tests/

# Build and publish the Web API project targeting .NET 8 (net8.0)
WORKDIR /src/TaskQueueApi
RUN dotnet publish -c Release -f net8.0 -o /app/publish

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Expose port 8080 and configure standard ASP.NET Core URL binding
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "TaskQueueApi.dll"]
