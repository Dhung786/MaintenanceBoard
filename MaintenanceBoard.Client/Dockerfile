FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY MaintenanceBoard.Client.csproj ./
RUN dotnet restore
COPY . ./
RUN dotnet publish MaintenanceBoard.Client.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MaintenanceBoard.Client.dll"]
