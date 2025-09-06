# STAGE 1: BUILD
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

COPY ["SLMS.API/SLMS.API.csproj", "SLMS.API/"]
COPY ["SLMS.Data/SLMS.Data.csproj", "SLMS.Data/"]
COPY ["SLMS.Domain/SLMS.Domain.csproj", "SLMS.Domain/"]
COPY ["SLMS.Entity/SLMS.Entity.csproj", "SLMS.Entity/"]

RUN dotnet restore "SLMS.API/SLMS.API.csproj"

COPY . .
WORKDIR "/src/SLMS.API"
RUN dotnet build "SLMS.API.csproj" -c Release -o /app/build

# STAGE 2: PUBLISH
FROM build AS publish
RUN dotnet publish "SLMS.API.csproj" -c Release -o /app/publish

# STAGE 3: RUNTIME
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Development
ENV ASPNETCORE_URLS=http://+:5279
ENV GOOGLE_APPLICATION_CREDENTIALS=/app/credentials.json
ENV GOOGLE_TOKEN_PATH=/app/token.json

EXPOSE 5279

ENTRYPOINT ["dotnet", "SLMS.API.dll"]