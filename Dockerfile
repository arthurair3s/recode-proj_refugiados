# syntax=docker/dockerfile:1

# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:5.0 AS build
WORKDIR /src

COPY Refugiados/Refugiados/Refugiados.csproj Refugiados/Refugiados/
RUN dotnet restore Refugiados/Refugiados/Refugiados.csproj

COPY Refugiados/ Refugiados/
RUN dotnet publish Refugiados/Refugiados/Refugiados.csproj \
    -c Release -o /app/publish --no-restore

# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:5.0 AS runtime
WORKDIR /app

# curl é usado pelo HEALTHCHECK
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

# usuário não-root
RUN groupadd --system --gid 1001 refugiados \
    && useradd --system --uid 1001 --gid refugiados --no-create-home refugiados

COPY --from=build --chown=refugiados:refugiados /app/publish .

USER refugiados

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=20s --retries=3 \
    CMD curl --fail --silent http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Refugiados.dll"]
