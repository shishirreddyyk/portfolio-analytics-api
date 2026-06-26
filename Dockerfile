FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/PortfolioAnalytics.Api/PortfolioAnalytics.Api.csproj src/PortfolioAnalytics.Api/
RUN dotnet restore src/PortfolioAnalytics.Api/PortfolioAnalytics.Api.csproj
COPY . .
RUN dotnet publish src/PortfolioAnalytics.Api/PortfolioAnalytics.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "PortfolioAnalytics.Api.dll"]
