# Multi-stage build: compile with the big SDK image, run on the small runtime image.

# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only the project files first and restore. Docker caches this layer,
# so packages are only downloaded again when a .csproj changes.
COPY DocSummarizer.slnx dotnet-tools.json ./
COPY src/DocSummarizer.Core/DocSummarizer.Core.csproj src/DocSummarizer.Core/
COPY src/DocSummarizer.Infrastructure/DocSummarizer.Infrastructure.csproj src/DocSummarizer.Infrastructure/
COPY src/DocSummarizer.Api/DocSummarizer.Api.csproj src/DocSummarizer.Api/
RUN dotnet restore src/DocSummarizer.Api/DocSummarizer.Api.csproj

# Now copy the source code and publish a release build.
COPY src/ src/
RUN dotnet publish src/DocSummarizer.Api/DocSummarizer.Api.csproj -c Release -o /app/publish --no-restore

# Build a migrations bundle: one executable that applies EF Core migrations to the database.
# The build starts the Api's setup code to find AppDbContext, so it needs placeholder settings.
# Real values come from docker compose when the bundle runs.
RUN dotnet tool restore \
 && Llm__ApiKey=build-placeholder \
    ConnectionStrings__Default="Server=placeholder;Database=placeholder" \
    dotnet ef migrations bundle \
      --project src/DocSummarizer.Infrastructure \
      --startup-project src/DocSummarizer.Api \
      --configuration Release \
      --output /app/migrate/efbundle

# ---- Runtime stage: the API ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS api
WORKDIR /app
COPY --from=build /app/publish .
# Uploaded files live here; docker compose mounts a volume so they survive restarts.
RUN mkdir -p /app/data/uploads && chown -R $APP_UID /app/data
# Run as the image's built-in non-root user, not root.
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080 \
    Storage__RootPath=/app/data/uploads
EXPOSE 8080
ENTRYPOINT ["dotnet", "DocSummarizer.Api.dll"]

# ---- Runtime stage: database migrations (runs once, then exits) ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS migrate
WORKDIR /app
COPY --from=build /app/migrate .
USER $APP_UID
ENTRYPOINT ["./efbundle"]