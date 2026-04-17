# ProductClientHub API

API RESTful para gerenciamento de clientes, desenvolvida como projeto de estudo e portfólio com foco em boas práticas de arquitetura, separação de responsabilidades e cobertura de testes.

## Objetivo

Construir uma API completa de CRUD de clientes aplicando conceitos como:

- Arquitetura em camadas (Controller → Service → Repository)
- Tratamento centralizado de exceções via Middleware
- Paginação e busca na listagem
- Validação de dados com Data Annotations
- Testes unitários com cobertura dos principais cenários

## Stack utilizada

- **.NET 10** / ASP.NET Core Web API
- **Entity Framework Core** com SQL Server
- **Swagger / OpenAPI** para documentação interativa
- **xUnit** + **Moq** + **FluentAssertions** para testes unitários

## Funcionalidades implementadas

- ✅ Cadastro de cliente com validação de e-mail único
- ✅ Listagem paginada com busca por nome ou e-mail
- ✅ Consulta de cliente por ID
- ✅ Atualização parcial de cliente (nome e/ou e-mail)
- ✅ Exclusão de cliente
- ✅ Tratamento global de exceções (400, 404, 500)
- ✅ 12 testes unitários cobrindo cenários de sucesso e erro

## Arquitetura

```
ProductClientHub.API            → Controllers, Services, Repositories, Middlewares, Data
ProductClientHub.Communication  → DTOs de Request e Response
ProductClientHub.Exceptions     → Exceções customizadas
ProductClientHub.Tests          → Testes unitários
```

## Endpoints

| Método | Endpoint              | Descrição                               |
|--------|-----------------------|-----------------------------------------|
| POST   | `/api/clients`        | Cadastrar novo cliente                  |
| GET    | `/api/clients`        | Listar clientes (paginação + busca)     |
| GET    | `/api/clients/{id}`   | Buscar cliente por ID                   |
| PUT    | `/api/clients/{id}`   | Atualizar cliente                       |
| DELETE | `/api/clients/{id}`   | Remover cliente                         |

## Como executar

1. Configure a connection string em `appsettings.json`
2. Execute as migrations:
   ```bash
   dotnet ef database update --project ProductClientHub.API
   ```
3. Rode a API:
   ```bash
   dotnet run --project ProductClientHub.API
   ```
4. Acesse o Swagger em `https://localhost:{porta}/swagger`

## Testes

```bash
dotnet test
```

## Melhorias futuras

- 🔐 Autenticação e autorização com JWT
- 🐳 Docker e docker-compose
- 📝 Logs estruturados com Serilog / ILogger
- 🔄 Troca de PUT para PATCH na atualização parcial
- ✅ Validação com FluentValidation
- ☁️ Deploy da API (Azure / Railway)
