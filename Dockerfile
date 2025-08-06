# Dockerfile for SchedulerSystem API (.NET 9)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5000
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore SchedulerSystem.API/SchedulerSystem.API.csproj
RUN dotnet publish SchedulerSystem.API/SchedulerSystem.API.csproj -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SchedulerSystem.API.dll"]
