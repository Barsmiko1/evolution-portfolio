# Builds the API in a container (multi-stage build from the Microsoft docs
# "Run an ASP.NET Core app in Docker containers").
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# copy the project file and restore as a separate layer
COPY ExpenseTracker.Api.csproj .
RUN dotnet restore

# copy everything else and publish
COPY . .
RUN dotnet publish -c Release -o /app --no-restore

# final image with only the ASP.NET Core runtime (listens on port 8080)
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app ./
ENTRYPOINT ["dotnet", "ExpenseTracker.Api.dll"]
