FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base_runtime
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build_env
WORKDIR /src

COPY ["src/Solicitudes.Api/Solicitudes.Api.csproj", "src/Solicitudes.Api/"]
COPY ["src/Solicitudes.Application/Solicitudes.Application.csproj", "src/Solicitudes.Application/"]
COPY ["src/Solicitudes.Domain/Solicitudes.Domain.csproj", "src/Solicitudes.Domain/"]
COPY ["src/Solicitudes.Infrastructure/Solicitudes.Infrastructure.csproj", "src/Solicitudes.Infrastructure/"]

RUN dotnet restore "src/Solicitudes.Api/Solicitudes.Api.csproj"

COPY . .

WORKDIR "/src/src/Solicitudes.Api"
RUN dotnet publish "Solicitudes.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base_runtime AS final
WORKDIR /app
COPY --from=build_env /app/publish .
ENTRYPOINT ["dotnet", "Solicitudes.Api.dll"]