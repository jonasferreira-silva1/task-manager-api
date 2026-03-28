# Task Manager API

![CI](https://github.com/SEU_USUARIO/task-manager-api/actions/workflows/ci.yml/badge.svg)

> Substitua `SEU_USUARIO` e o nome do repositório no link do badge após publicar no GitHub.

---

## Por que este projeto existe

Este repositório nasceu como um **laboratório pessoal**: um lugar para exercitar **C# e o ecossistema .NET** com calma — da sintaxe e convenções da linguagem até os **fundamentos de uma API REST** que você encontraria em um time de produto: camadas bem separadas, persistência relacional, segurança com JWT, testes automatizados e um pipeline de CI que roda a cada push.

A ideia não é “mais um CRUD genérico”, e sim **contar uma história clara no código**: cada pasta tem um papel; o fluxo HTTP não vaza regra de negócio para o banco; o token JWT carrega o mínimo de identidade para isolar os dados por usuário. Se você é recrutador(a), espero que isso apareça em poucos minutos ao abrir a solução. Se você é dev em aprendizado, pode usar o mesmo mapa mental em outros stacks — só mudam as bibliotecas.

---

## Arquitetura em camadas

```
Cliente HTTP
    → Controller (ASP.NET Core): HTTP, validação de entrada, respostas
    → Service: regras de negócio, orquestração
    → Repository: consultas e persistência (EF Core)
    → PostgreSQL
```

Transversal a isso: **JWT + autenticação**, **Swagger** para explorar a API, **xUnit + Moq** para testes unitários e **GitHub Actions** para build e testes contínuos.

---

## Stack

| Tecnologia | Uso |
|------------|-----|
| **.NET 7** / **C#** | API Web, tipagem forte, `async`/`await` |
| **ASP.NET Core** | Controllers, middleware, DI nativa |
| **Entity Framework Core** | ORM, migrações, PostgreSQL |
| **JWT Bearer** | Autenticação stateless |
| **Docker Compose** | PostgreSQL local em um comando |
| **xUnit + Moq** | Testes unitários |
| **GitHub Actions** | CI |

---

## Pré-requisitos

- [.NET SDK 7](https://dotnet.microsoft.com/download/dotnet/7.0)
- [Docker](https://www.docker.com/) (apenas para subir o PostgreSQL via Compose)

---

## Como rodar localmente

### 1. Banco de dados

Na raiz do repositório:

```bash
docker compose up -d
```

Isso sobe o Postgres na porta **5432** com banco `taskmanager`, usuário e senha `postgres` (configurável em `appsettings.json`).

### 2. API

```bash
cd TaskManager.Api
dotnet run
```

Na primeira execução, as **migrações** são aplicadas automaticamente (`Program.cs`). A API segue o perfil de launch (HTTPS) — confira a URL no console (ex.: `https://localhost:7xxx`).

### 3. Swagger

Com o ambiente **Development**, o Swagger UI fica disponível em `/swagger`. Use **Authorize** e cole `Bearer {seu_token}` após registrar ou fazer login.

---

## Configuração (JWT e conexão)

Edite `TaskManager.Api/appsettings.json` ou use variáveis de ambiente (recomendado em produção):

| Chave | Descrição |
|-------|-----------|
| `ConnectionStrings:DefaultConnection` | String de conexão Npgsql |
| `Jwt:Secret` | Chave simétrica longa o suficiente para HS256 |
| `Jwt:Issuer` / `Jwt:Audience` | Emissor e audiência do token |
| `Jwt:ExpirationMinutes` | Validade do JWT |

**Nunca** commite segredos reais; em produção use Azure Key Vault, variáveis de ambiente ou User Secrets.

---

## Endpoints principais

| Método | Rota | Autenticação | Descrição |
|--------|------|--------------|-----------|
| `POST` | `/api/auth/register` | Não | Cria usuário e devolve JWT |
| `POST` | `/api/auth/login` | Não | Login e JWT |
| `GET` | `/api/tasks` | Bearer | Lista tarefas do usuário |
| `POST` | `/api/tasks` | Bearer | Cria tarefa |
| `PUT` | `/api/tasks/{id}` | Bearer | Atualiza tarefa |
| `DELETE` | `/api/tasks/{id}` | Bearer | Remove tarefa |

Corpo de criação/edição de tarefa (JSON): `title`, `description` (opcional), `status` (opcional: `Pending`, `InProgress`, `Done`).

---

## Testes

```bash
dotnet test
```

Os testes unitários focam a camada de **serviço**, com repositórios mockados — rápidos e sem depender do Postgres.

---

## CI (GitHub Actions)

O workflow em `.github/workflows/ci.yml` executa `dotnet restore`, `dotnet build` e `dotnet test` em pushes e pull requests para `main`/`master`. Após configurar o repositório remoto, atualize o badge no topo deste README.

---

## Estrutura de pastas (resumo)

```
TaskManager.Api/
  Controllers/     # Entrada HTTP
  Services/        # Regras de negócio
  Repositories/    # Acesso a dados
  Models/          # Entidades
  DTOs/            # Contratos de API
  Data/            # DbContext
  Security/        # JWT
  Middleware/      # Tratamento global de erros
```

---

## Licença

Uso educacional e de portfólio — adapte como quiser.
