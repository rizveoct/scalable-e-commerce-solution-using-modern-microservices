# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ../../.. .
RUN dotnet restore src/Services/$service/$service.Api/$service.Api.csproj || true
RUN dotnet publish src/Services/$service/$service.Api/$service.Api.csproj -c Release -o /app/publish /p:UseAppHost=false || true

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "$service.Api.dll"]
