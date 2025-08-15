# STAGE 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy everything (project file first for caching)
COPY *.sln .
COPY BlogApp.csproj ./
RUN dotnet restore BlogApp.csproj

COPY . ./
RUN dotnet publish BlogApp.csproj -c Release -o /app/publish

# STAGE 2: Create the runtime container
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 80
ENTRYPOINT ["dotnet", "BlogApp.dll"]
