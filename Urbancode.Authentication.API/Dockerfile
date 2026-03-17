FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
RUN useradd -u 1657 auth-api
USER auth-api
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Urbancode.Authentication.API/Urbancode.Authentication.API.csproj", "Urbancode.Authentication.API/"]
COPY ["Urbancode.Authentication.Models/Urbancode.Authentication.Models.csproj", "Urbancode.Authentication.Models/"]
RUN dotnet restore "Urbancode.Authentication.API/Urbancode.Authentication.API.csproj"
COPY . .
WORKDIR "/src/Urbancode.Authentication.API"
RUN dotnet build "./Urbancode.Authentication.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Urbancode.Authentication.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Urbancode.Authentication.API.dll"]
