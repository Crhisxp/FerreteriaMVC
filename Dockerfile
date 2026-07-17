# Stage 1: Build and Publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files first to leverage Docker cache for NuGet restore
COPY FerreteriaMVC.sln ./
COPY src/FerreteriaMVC.Web/FerreteriaMVC.Web.csproj src/FerreteriaMVC.Web/
COPY tests/FerreteriaMVC.Tests/FerreteriaMVC.Tests.csproj tests/FerreteriaMVC.Tests/

# Restore NuGet packages
RUN dotnet restore

# Copy all remaining source code
COPY . .

# Build and publish the web application
WORKDIR /src/src/FerreteriaMVC.Web
RUN dotnet publish -c Release -o /app/publish --no-restore

# Stage 2: Runtime Environment
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# Copy published output from the build stage
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "FerreteriaMVC.Web.dll"]
