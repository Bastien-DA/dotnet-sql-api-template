FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
ARG TARGETARCH
WORKDIR /src

COPY Directory.Packages.props global.json ./
COPY src/Domain/Domain.csproj src/Domain/
COPY src/Infrastructure/Infrastructure.csproj src/Infrastructure/
COPY src/ServiceDefaults/ServiceDefaults.csproj src/ServiceDefaults/
COPY src/Api/Api.csproj src/Api/
COPY src/MigrationService/MigrationService.csproj src/MigrationService/
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages \
    dotnet restore src/Api/Api.csproj -a $TARGETARCH \
    && dotnet restore src/MigrationService/MigrationService.csproj -a $TARGETARCH

COPY src/ src/

RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages \
    dotnet publish src/Api/Api.csproj -c Release -a $TARGETARCH --no-restore -o /app/api \
        -p:UseAppHost=false -p:DebugType=none -p:SatelliteResourceLanguages=en \
    && dotnet publish src/MigrationService/MigrationService.csproj -c Release -a $TARGETARCH --no-restore -o /app/migrations \
        -p:UseAppHost=false -p:DebugType=none -p:SatelliteResourceLanguages=en

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
COPY --link --from=build /app .

USER $APP_UID
EXPOSE 8080

ENTRYPOINT ["/bin/sh", "-c", "cd /app/migrations && dotnet MigrationService.dll && cd /app/api && exec dotnet Api.dll"]
