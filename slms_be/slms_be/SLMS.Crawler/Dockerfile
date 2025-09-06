# STAGE 1: BUILD
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

# Copy only project files for better layer caching
COPY ["SLMS.Crawler/SLMS.Crawler.csproj", "SLMS.Crawler/"]
COPY ["SLMS.Data/SLMS.Data.csproj", "SLMS.Data/"]
COPY ["SLMS.Entity/SLMS.Entity.csproj", "SLMS.Entity/"]

# Restore dependencies
RUN dotnet restore "SLMS.Crawler/SLMS.Crawler.csproj"

# Copy remaining source code
COPY . .

# Build project
WORKDIR "/src/SLMS.Crawler"
RUN dotnet build "SLMS.Crawler.csproj" -c Release -o /app/build

# STAGE 2: PUBLISH
FROM build AS publish
RUN dotnet publish "SLMS.Crawler.csproj" -c Release -o /app/publish

# STAGE 3: RUNTIME
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app

# Copy published output
COPY --from=publish /app/publish .

# Environment configuration
ENV ASPNETCORE_ENVIRONMENT=Development
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV TZ=Asia/Ho_Chi_Minh

# Network configuration
EXPOSE 5036

# Storage configuration
VOLUME /app/data

# Startup command
ENTRYPOINT ["dotnet", "SLMS.Crawler.dll"]