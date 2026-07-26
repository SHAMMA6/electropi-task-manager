# Multi-stage build for the ASP.NET Core API. Build context is the repository root
# (see docker-compose.yml) so all referenced projects are available for restore.

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy only the project files first so `restore` is cached until a .csproj changes.
COPY src/ElectroPi.TaskManager.Domain/*.csproj src/ElectroPi.TaskManager.Domain/
COPY src/ElectroPi.TaskManager.Application/*.csproj src/ElectroPi.TaskManager.Application/
COPY src/ElectroPi.TaskManager.Infrastructure/*.csproj src/ElectroPi.TaskManager.Infrastructure/
COPY src/ElectroPi.TaskManager.Api/*.csproj src/ElectroPi.TaskManager.Api/
RUN dotnet restore src/ElectroPi.TaskManager.Api/ElectroPi.TaskManager.Api.csproj

# Copy the rest of the source and publish.
COPY src/ src/
RUN dotnet publish src/ElectroPi.TaskManager.Api/ElectroPi.TaskManager.Api.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./

# Run as the image's built-in non-root user; give it a writable logs directory.
RUN mkdir -p /app/logs && chown -R 1654:1654 /app/logs
USER app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "ElectroPi.TaskManager.Api.dll"]
