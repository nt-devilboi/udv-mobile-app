# Сборка из корня репозитория: docker build -f src/RandomCoffee.Api/Dockerfile .
# (корень нужен, потому что API ссылается на проект Contracts)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/RandomCoffee.Contracts/RandomCoffee.Contracts.csproj src/RandomCoffee.Contracts/
COPY src/RandomCoffee.Api/RandomCoffee.Api.csproj src/RandomCoffee.Api/
RUN dotnet restore src/RandomCoffee.Api/RandomCoffee.Api.csproj
COPY src/RandomCoffee.Contracts/ src/RandomCoffee.Contracts/
COPY src/RandomCoffee.Api/ src/RandomCoffee.Api/
RUN dotnet publish src/RandomCoffee.Api/RandomCoffee.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://0.0.0.0:5080
EXPOSE 5080
USER $APP_UID
ENTRYPOINT ["dotnet", "RandomCoffee.Api.dll"]
