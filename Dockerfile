# ── Stage 1: Build ──────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the project file and restore dependencies
COPY SmartChildGrowth/SmartChildGrowth.csproj SmartChildGrowth/
RUN dotnet restore SmartChildGrowth/SmartChildGrowth.csproj

# Copy everything else and build
COPY SmartChildGrowth/ SmartChildGrowth/
WORKDIR /src/SmartChildGrowth
RUN dotnet publish SmartChildGrowth.csproj -c Release -o /app/publish --no-restore

# ── Stage 2: Runtime ─────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy published output from build stage
COPY --from=build /app/publish .

# Railway sets PORT env variable — ASP.NET Core reads ASPNETCORE_URLS
ENV ASPNETCORE_URLS=http://+:$PORT
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

ENTRYPOINT ["dotnet", "SmartChildGrowth.dll"]
