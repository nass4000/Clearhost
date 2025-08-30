# .NET 8 ASP.NET Core container for the panel API
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and restore
COPY ../../WordpressHostingService.sln ./
COPY ../../WordpressHostingService.Core/ ./WordpressHostingService.Core/
COPY ../../WordpressHostingService.Infrastructure/ ./WordpressHostingService.Infrastructure/
COPY . ./WordpressHostingService.Api/

RUN dotnet restore WordpressHostingService.Api/WordpressHostingService.Api.csproj
RUN dotnet publish WordpressHostingService.Api/WordpressHostingService.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish ./
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "WordpressHostingService.Api.dll"]

