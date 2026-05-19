FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY services/CatalogService/CatalogService.csproj .
RUN dotnet restore "CatalogService.csproj"

COPY services/CatalogService/ .
RUN dotnet publish "CatalogService.csproj" -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "CatalogService.dll"]
