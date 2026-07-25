# syntax=docker/dockerfile:1

# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files first to leverage Docker layer caching on restore.
# Directory.Build.props must come along: it supplies TargetFramework and the
# shared build settings the projects rely on.
COPY Photiphy.slnx Directory.Build.props ./
COPY src/Photiphy.Domain/Photiphy.Domain.csproj src/Photiphy.Domain/
COPY src/Photiphy.Application/Photiphy.Application.csproj src/Photiphy.Application/
COPY src/Photiphy.Infrastructure/Photiphy.Infrastructure.csproj src/Photiphy.Infrastructure/
COPY src/Photiphy.Api/Photiphy.Api.csproj src/Photiphy.Api/
RUN dotnet restore src/Photiphy.Api/Photiphy.Api.csproj

# Copy the rest of the source and publish.
COPY . .
RUN dotnet publish src/Photiphy.Api/Photiphy.Api.csproj \
    -c Release -o /app/publish /p:UseAppHost=false

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# The aspnet image listens on 8080 by default (ASPNETCORE_HTTP_PORTS=8080).
EXPOSE 8080
ENTRYPOINT ["dotnet", "Photiphy.Api.dll"]
