FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base

WORKDIR /app

# root olarak klasör oluştur
USER root

RUN mkdir -p /app/wwwroot/lesson-images \
    && chown -R 1001:1001 /app

# non-root olarak çalış
#USER 1001

EXPOSE 8080
EXPOSE 8081


FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["Timemula.WebApi/Timemula.WebApi.csproj", "Timemula.WebApi/"]
COPY ["Timemula.Infrastructure/Timemula.Infrastructure.csproj", "Timemula.Infrastructure/"]
COPY ["Timemula.Persistence/Timemula.Persistence.csproj", "Timemula.Persistence/"]
COPY ["Timemula.Application/Timemula.Application.csproj", "Timemula.Application/"]
COPY ["Timemula.Domain/Timemula.Domain.csproj", "Timemula.Domain/"]
COPY ["Timemula.Service/Timemula.Service.csproj", "Timemula.Service/"]

RUN dotnet restore "./Timemula.WebApi/Timemula.WebApi.csproj"
COPY . .

WORKDIR "/src/Timemula.WebApi"
RUN dotnet build "Timemula.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build


FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Timemula.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Timemula.WebApi.dll"]