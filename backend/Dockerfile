# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copy solution and project files for dependency restoring
COPY ProLink.sln .
COPY src/ProLink.Domain/ProLink.Domain.csproj src/ProLink.Domain/
COPY src/ProLink.Application/ProLink.Application.csproj src/ProLink.Application/
COPY src/ProLink.Infrastructure/ProLink.Infrastructure.csproj src/ProLink.Infrastructure/
COPY src/ProLink.API/ProLink.API.csproj src/ProLink.API/

RUN dotnet restore

# Copy source and publish
COPY src/ src/
RUN dotnet publish src/ProLink.API/ProLink.API.csproj -c Release -o /app/publish

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
EXPOSE 8081

ENTRYPOINT ["dotnet", "ProLink.API.dll"]
