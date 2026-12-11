# Development only: migrates the database and seeds the development organisation. Not part of the API image.
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY . .
RUN dotnet restore "./src/Mycelium.Api.DevSeeder/Mycelium.Api.DevSeeder.csproj"
WORKDIR "/src/src/Mycelium.Api.DevSeeder"
RUN dotnet publish "./Mycelium.Api.DevSeeder.csproj" -c $BUILD_CONFIGURATION -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Mycelium.Api.DevSeeder.dll"]
