FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY OtaiDesk.csproj .
RUN dotnet restore OtaiDesk.csproj
COPY . .
RUN dotnet publish OtaiDesk.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "OtaiDesk.dll"]
