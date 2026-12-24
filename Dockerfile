FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/PocketRankingsWeb/PocketRankingsWeb.csproj src/PocketRankingsWeb/
RUN dotnet restore src/PocketRankingsWeb/PocketRankingsWeb.csproj
COPY src/PocketRankingsWeb/ src/PocketRankingsWeb/
RUN dotnet publish src/PocketRankingsWeb/PocketRankingsWeb.csproj -c Release -o /app/publish --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet","PocketRankingsWeb.dll"]
