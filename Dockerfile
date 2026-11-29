
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY SmartChildGrowth/SmartChildGrowth.csproj SmartChildGrowth/

RUN dotnet restore SmartChildGrowth/SmartChildGrowth.csproj

COPY SmartChildGrowth/ SmartChildGrowth/

WORKDIR /src/SmartChildGrowth

RUN dotnet publish SmartChildGrowth.csproj -c Release -o /app/publish --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

ENTRYPOINT ["dotnet", "SmartChildGrowth.dll"]
