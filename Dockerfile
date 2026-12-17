# syntax=docker/dockerfile:1

# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Refugiados/Refugiados/Refugiados.csproj Refugiados/Refugiados/
RUN dotnet restore Refugiados/Refugiados/Refugiados.csproj

COPY Refugiados/ Refugiados/
RUN dotnet publish Refugiados/Refugiados/Refugiados.csproj \
    -c Release -o /app/publish --no-restore

# ---------- healthcheck ----------
# O healthcheck é um binário próprio: nada é instalado no runtime,
# a imagem fica menor e não depende de curl na imagem base.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS healthcheck
WORKDIR /hc
RUN dotnet new console -o . --no-restore \
    && printf '%s\n' \
      'using System;' \
      'using System.Net.Http;' \
      'using System.Threading.Tasks;' \
      'class Program {' \
      '  static async Task<int> Main() {' \
      '    var url = Environment.GetEnvironmentVariable("HEALTHCHECK_URL")' \
      '              ?? "http://localhost:8080/health";' \
      '    try {' \
      '      using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(4) };' \
      '      var resposta = await http.GetAsync(url);' \
      '      return resposta.IsSuccessStatusCode ? 0 : 1;' \
      '    } catch { return 1; }' \
      '  }' \
      '}' > Program.cs \
    && dotnet publish -c Release -o /hc/publish

# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS runtime
WORKDIR /app

# usuário não-root
RUN addgroup --system --gid 1001 refugiados \
    && adduser --system --uid 1001 --ingroup refugiados --no-create-home refugiados

COPY --from=build --chown=refugiados:refugiados /app/publish .
COPY --from=healthcheck --chown=refugiados:refugiados /hc/publish /healthcheck

USER refugiados

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    Https__RedirectEnabled=false \
    DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=25s --retries=3 \
    CMD ["dotnet", "/healthcheck/hc.dll"]

ENTRYPOINT ["dotnet", "Refugiados.dll"]
