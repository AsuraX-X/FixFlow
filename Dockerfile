FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY FixFlow.csproj .
RUN dotnet restore FixFlow.csproj

COPY . .
RUN dotnet publish FixFlow.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# EF Core's SQLite provider needs this directory to already exist.
RUN mkdir -p /app/Data

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "FixFlow.dll"]
