# Dockerfile for WebSearch (Blazor WASM)
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["WebSearch/WebSearch.csproj", "WebSearch/"]
RUN dotnet restore "WebSearch/WebSearch.csproj"
COPY . .
WORKDIR "/src/WebSearch"
RUN dotnet publish "WebSearch.csproj" -c Release -o /app/publish

FROM nginx:alpine AS final
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
