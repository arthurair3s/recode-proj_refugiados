# Changelog

Formato [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/),
versionamento [SemVer](https://semver.org/lang/pt-BR/).

## [1.1.0]

### Adicionado
- `CHANGELOG.md` e documentação do fluxo de branches no README.

## [1.0.1]

### Corrigido
- `Microsoft.VisualStudio.Web.CodeGeneration.Design` deixou de ir para a imagem
  publicada. É ferramenta de desenvolvimento e estava inflando a imagem e a
  superfície de ataque.

## [1.0.0]

### Adicionado
- `Dockerfile` multi-stage com usuário não-root e `HEALTHCHECK`.
- `docker-compose.yml` com a aplicação e o SQL Server.
- Endpoint `/health`.
- Dez testes unitários xUnit.
- Pipeline no GitHub Actions: testes, Gitleaks, Semgrep, SonarCloud, Trivy,
  homologação, OWASP ZAP e produção com aprovação manual.
- `.gitignore` e `.dockerignore`.

### Alterado
- A connection string passou a vir da variável `ConnectionStrings__Refugiados`.
  Antes estava escrita em `Models/BancoDeDados.cs`.
- O redirecionamento para HTTPS virou opcional, para o container servir HTTP
  na 8080 e deixar o TLS no ingress.

### Removido
- Todo o histórico de `.vs/`, `obj/`, `bin/`, `*.csproj.user`, `Acalanto.zip`
  e caches de IDE: **195 arquivos**, com o `.git` caindo de **31 MB para 3 MB**.

## Fluxo de branches

```
main        produção, só recebe merge de release/ ou hotfix/
develop     integração, base das features
feature/*   uma por mudança, PR para develop
release/*   congelamento de versão, merge em main e de volta em develop
hotfix/*    correção urgente a partir de main
```
