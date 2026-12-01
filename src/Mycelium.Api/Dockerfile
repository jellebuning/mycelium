FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY ["Directory.Packages.props", "Directory.Build.props", "./"]
COPY ["src/Mycelium.Api/Mycelium.Api.csproj", "src/Mycelium.Api/"]
COPY ["src/Mycelium.Api.Auth/Mycelium.Api.Auth.csproj", "src/Mycelium.Api.Auth/"]
COPY ["src/Mycelium.Api.Core/Mycelium.Api.Core.csproj", "src/Mycelium.Api.Core/"]
COPY ["src/Mycelium.Api.Devices/Mycelium.Api.Devices.csproj", "src/Mycelium.Api.Devices/"]
COPY ["src/Mycelium.Api.EntityFramework/Mycelium.Api.EntityFramework.csproj", "src/Mycelium.Api.EntityFramework/"]
COPY ["src/Mycelium.Api.Organisations/Mycelium.Api.Organisations.csproj", "src/Mycelium.Api.Organisations/"]
COPY ["src/Mycelium.Api.Users/Mycelium.Api.Users.csproj", "src/Mycelium.Api.Users/"]
COPY ["src/Mycelium.Common/Mycelium.Common.csproj", "src/Mycelium.Common/"]
RUN dotnet restore "src/Mycelium.Api/Mycelium.Api.csproj"
COPY [".editorconfig", "./"]
COPY ["src/", "src/"]
RUN dotnet publish "src/Mycelium.Api/Mycelium.Api.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Mycelium.Api.dll"]
