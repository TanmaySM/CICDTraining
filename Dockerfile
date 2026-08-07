FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY CICDTraining.API/CICDTraining.API.csproj CICDTraining.API/
RUN dotnet restore CICDTraining.API/CICDTraining.API.csproj

COPY CICDTraining.API/ CICDTraining.API/
WORKDIR /src/CICDTraining.API
RUN dotnet publish --configuration Release --no-restore --output /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ARG APP_VERSION=local

ENV ASPNETCORE_HTTP_PORTS=8080
ENV APP_VERSION=$APP_VERSION
EXPOSE 8080

COPY --from=build /app/publish .

USER $APP_UID
ENTRYPOINT ["dotnet", "CICDTraining.API.dll"]
