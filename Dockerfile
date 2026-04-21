# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY TruncatedConeCalculator.csproj ./
RUN dotnet restore TruncatedConeCalculator.csproj

COPY . .
RUN dotnet publish TruncatedConeCalculator.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./

# Many cloud hosts (Render, Railway, Fly.io, etc.) inject a PORT env var.
# Bind to that if it exists, otherwise default to 8080.
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-8080} dotnet TruncatedConeCalculator.dll"]
