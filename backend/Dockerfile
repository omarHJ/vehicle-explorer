# Build with the full SDK, then keep only the published app on the small runtime image.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Project files first: Docker reuses the restored packages until one of these changes.
COPY global.json ./
COPY src/VehicleExplorer.Api/VehicleExplorer.Api.csproj src/VehicleExplorer.Api/
COPY src/VehicleExplorer.Application/VehicleExplorer.Application.csproj src/VehicleExplorer.Application/
COPY src/VehicleExplorer.Infrastructure/VehicleExplorer.Infrastructure.csproj src/VehicleExplorer.Infrastructure/
RUN dotnet restore src/VehicleExplorer.Api

COPY src/ src/
RUN dotnet publish src/VehicleExplorer.Api --no-restore -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# A non-root user that comes with the image. The app listens on port 8080 by default.
USER $APP_UID
ENTRYPOINT ["dotnet", "VehicleExplorer.Api.dll"]
