# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["WebServices/VehicleInventory/VehicleInventory.WebAPI/VehicleInventory.WebAPI.csproj", "WebServices/VehicleInventory/VehicleInventory.WebAPI/"]
COPY ["Shared.kernel/CarRental.Common.Middleware/CarRental.Common.Middleware.csproj", "Shared.kernel/CarRental.Common.Middleware/"]
COPY ["WebServices/VehicleInventory/VehicleInventory.Application/VehicleInventory.Application.csproj", "WebServices/VehicleInventory/VehicleInventory.Application/"]
COPY ["WebServices/VehicleInventory/VehicleInventory.Domain/VehicleInventory.Domain.csproj", "WebServices/VehicleInventory/VehicleInventory.Domain/"]
COPY ["WebServices/VehicleInventory/VehicleInventory.Infrastructure/VehicleInventory.Infrastructure.csproj", "WebServices/VehicleInventory/VehicleInventory.Infrastructure/"]
RUN dotnet restore "./WebServices/VehicleInventory/VehicleInventory.WebAPI/VehicleInventory.WebAPI.csproj"
COPY . .
WORKDIR "/src/WebServices/VehicleInventory/VehicleInventory.WebAPI"
RUN dotnet build "./VehicleInventory.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./VehicleInventory.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VehicleInventory.WebAPI.dll"]