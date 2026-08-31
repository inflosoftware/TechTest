FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY Directory.Build.props .
COPY ["UserManagement.Web/UserManagement.Web.csproj", "UserManagement.Web/"]
COPY ["UserManagement.Services/UserManagement.Services.csproj", "UserManagement.Services/"]
COPY ["UserManagement.Data/UserManagement.Data.csproj", "UserManagement.Data/"]
RUN dotnet restore "UserManagement.Web/UserManagement.Web.csproj"

COPY . .
WORKDIR /src/UserManagement.Web
RUN dotnet build "UserManagement.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "UserManagement.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "UserManagement.Web.dll"]
