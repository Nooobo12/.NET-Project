FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY services/IdentityService/IdentityService.csproj .
RUN dotnet restore "IdentityService.csproj"

COPY services/IdentityService/ .
RUN dotnet publish "IdentityService.csproj" -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "IdentityService.dll"]
