FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY services/OrderingService/OrderingService.csproj .
RUN dotnet restore "OrderingService.csproj"

COPY services/OrderingService/ .
RUN dotnet publish "OrderingService.csproj" -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "OrderingService.dll"]
