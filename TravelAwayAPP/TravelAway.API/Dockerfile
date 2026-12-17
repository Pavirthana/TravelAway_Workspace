# syntax=docker/dockerfile:1

# Stage 1: Restore & Publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project file first for optimal Docker layer caching
COPY ["TravelAway.API/TravelAway.API.csproj", "TravelAway.API/"]
RUN dotnet restore "TravelAway.API/TravelAway.API.csproj"

# Copy remaining source and publish
COPY ["TravelAway.API/", "TravelAway.API/"]
WORKDIR "/src/TravelAway.API"
RUN dotnet publish "TravelAway.API.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Stage 2: Minimal Non-Root Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Configure standard non-privileged container port
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

COPY --from=build /app/publish .

# Run as built-in non-root 'app' user provided by .NET 8 images
USER $APP_UID

# Verify liveness via /health/live (uses /bin/bash TCP or curl-free dotnet check if curl unavailable)
HEALTHCHECK --interval=30s --timeout=5s --start-period=15s --retries=3 \
    CMD bash -c 'exec 3<>/dev/tcp/127.0.0.1/8080 && printf "GET /health/live HTTP/1.1\r\nHost: localhost\r\nConnection: close\r\n\r\n" >&3 && grep -q "200 OK" <&3' || exit 1

ENTRYPOINT ["dotnet", "TravelAway.API.dll"]
