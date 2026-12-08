FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY ["Directory.Packages.props", "Directory.Build.props", "./"]
COPY ["src/Mycelium.Api/Mycelium.Api.csproj", "src/Mycelium.Api/"]
COPY ["src/Mycelium.Api.Features.Identity/Mycelium.Api.Features.Identity.csproj", "src/Mycelium.Api.Features.Identity/"]
COPY ["src/Mycelium.Api.Authentication.Abstractions/Mycelium.Api.Authentication.Abstractions.csproj", "src/Mycelium.Api.Authentication.Abstractions/"]
COPY ["src/Mycelium.Api.Authentication/Mycelium.Api.Authentication.csproj", "src/Mycelium.Api.Authentication/"]
COPY ["src/Mycelium.Api.Endpoints.Abstractions/Mycelium.Api.Endpoints.Abstractions.csproj", "src/Mycelium.Api.Endpoints.Abstractions/"]
COPY ["src/Mycelium.Api.Endpoints/Mycelium.Api.Endpoints.csproj", "src/Mycelium.Api.Endpoints/"]
COPY ["src/Mycelium.Api.Features.Devices/Mycelium.Api.Features.Devices.csproj", "src/Mycelium.Api.Features.Devices/"]
COPY ["src/Mycelium.Api.Features.Jobs/Mycelium.Api.Features.Jobs.csproj", "src/Mycelium.Api.Features.Jobs/"]
COPY ["src/Mycelium.Api.Persistence/Mycelium.Api.Persistence.csproj", "src/Mycelium.Api.Persistence/"]
COPY ["src/Mycelium.Api.Persistence.Abstractions/Mycelium.Api.Persistence.Abstractions.csproj", "src/Mycelium.Api.Persistence.Abstractions/"]
COPY ["src/Mycelium.Api.Persistence.EfCore/Mycelium.Api.Persistence.EfCore.csproj", "src/Mycelium.Api.Persistence.EfCore/"]
COPY ["src/Mycelium.Api.Features.Organisations/Mycelium.Api.Features.Organisations.csproj", "src/Mycelium.Api.Features.Organisations/"]
COPY ["src/Mycelium.Api.Messaging.Abstractions/Mycelium.Api.Messaging.Abstractions.csproj", "src/Mycelium.Api.Messaging.Abstractions/"]
COPY ["src/Mycelium.Api.Messaging.SignalR/Mycelium.Api.Messaging.SignalR.csproj", "src/Mycelium.Api.Messaging.SignalR/"]
COPY ["src/Mycelium.Contracts/Mycelium.Contracts.csproj", "src/Mycelium.Contracts/"]
RUN dotnet restore "src/Mycelium.Api/Mycelium.Api.csproj"
COPY [".editorconfig", "./"]
COPY ["src/", "src/"]
RUN dotnet publish "src/Mycelium.Api/Mycelium.Api.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Mycelium.Api.dll"]
