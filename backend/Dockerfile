# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY Recruitment.API/Recruitment.API.csproj Recruitment.API/
COPY Recruitment.Application/Recruitment.Application.csproj Recruitment.Application/
COPY Recruitment.Core/Recruitment.Core.csproj Recruitment.Core/
COPY Recruitment.Infrastructure/Recruitment.Infrastructure.csproj Recruitment.Infrastructure/

RUN dotnet restore Recruitment.API/Recruitment.API.csproj

# Copy everything else and build
COPY . .
WORKDIR /src/Recruitment.API
RUN dotnet build -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Create directory for videos
RUN mkdir -p /app/wwwroot/videos

# Copy published app
COPY --from=publish /app/publish .

EXPOSE 8080
EXPOSE 8081

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "Recruitment.API.dll"]

