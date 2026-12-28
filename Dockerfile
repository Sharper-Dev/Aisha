FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Aisha.csproj src/
RUN dotnet restore src/Aisha.csproj

COPY src/ src/
RUN test -f src/gemini-config.json && dotnet publish src/Aisha.csproj --configuration Release --output /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app

RUN mkdir -p /data && chown "$APP_UID":"$APP_UID" /data
COPY --from=build /app/publish/ ./

ENV Database__ConnectionString="Data Source=/data/BotDb.db"
USER $APP_UID
ENTRYPOINT ["dotnet", "Aisha.dll"]
