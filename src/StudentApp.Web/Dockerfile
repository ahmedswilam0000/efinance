# Build from the repository root: docker build -f src/StudentApp.Web/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/StudentApp.Domain/StudentApp.Domain.csproj src/StudentApp.Domain/
COPY src/StudentApp.Application/StudentApp.Application.csproj src/StudentApp.Application/
COPY src/StudentApp.Infrastructure/StudentApp.Infrastructure.csproj src/StudentApp.Infrastructure/
COPY src/StudentApp.Web/StudentApp.Web.csproj src/StudentApp.Web/
RUN dotnet restore src/StudentApp.Web/StudentApp.Web.csproj

COPY src/StudentApp.Domain/ src/StudentApp.Domain/
COPY src/StudentApp.Application/ src/StudentApp.Application/
COPY src/StudentApp.Infrastructure/ src/StudentApp.Infrastructure/
COPY src/StudentApp.Web/ src/StudentApp.Web/

RUN dotnet publish src/StudentApp.Web/StudentApp.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "StudentApp.Web.dll"]
