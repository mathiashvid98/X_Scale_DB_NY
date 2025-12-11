# Dockerfile for LoadBalancer
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Kopier hele repositoriet ind i build-konteksten, så alle referenced projekter findes
COPY . .

# (Valgfrit) Sikr NuGet-kilden, nyttigt hvis du har proxy/firewall-problemer
RUN dotnet nuget add source https://api.nuget.org/v3/index.json -n nuget.org || true

# Restore specifikt projekt (kan også være løsningen .sln)
RUN dotnet restore "LoadBalancer/LoadBalancer.csproj" --disable-parallel

WORKDIR "/src/LoadBalancer"
RUN dotnet publish "LoadBalancer.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LoadBalancer.dll"]
