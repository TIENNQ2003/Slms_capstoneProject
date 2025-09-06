# STAGE 1: BUILD
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

COPY ["SLMS.AI/SLMS.AI.csproj", "SLMS.AI/"]
COPY ["SLMS.Data/SLMS.Data.csproj", "SLMS.Data/"]
COPY ["SLMS.Entity/SLMS.Entity.csproj", "SLMS.Entity/"]
RUN dotnet restore "SLMS.AI/SLMS.AI.csproj"

COPY . .
WORKDIR "/src/SLMS.AI"
RUN dotnet build "SLMS.AI.csproj" -c Release -o /app/build

# STAGE 2: PUBLISH
FROM build AS publish
RUN dotnet publish "SLMS.AI.csproj" -c Release -o /app/publish

# STAGE 3: RUNTIME
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Development
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV AI_MODEL_CONFIG_PATH=/app/configs/model-config.json

EXPOSE 5072

VOLUME /app/models
VOLUME /app/configs
ENTRYPOINT ["dotnet", "SLMS.AI.dll"]