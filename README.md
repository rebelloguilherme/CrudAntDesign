# CrudAntDesign

Projeto de estudo fullstack: **ASP.NET Core 8 + MySQL** no backend e **React + Ant Design** no frontend.

O objetivo central é didático — comparar, lado a lado, duas formas de acessar o mesmo banco de dados a partir do mesmo backend:

- **Entity Framework Core** (ORM, code-first, LINQ)
- **Dapper** (micro-ORM, SQL escrito à mão)

As duas implementações são **completas e independentes** (cada uma com seu próprio repositório, serviço e controller), mas **leem e escrevem na mesma tabela `produtos`** do MySQL. Ou seja: um produto criado pela trilha EF Core aparece imediatamente na trilha Dapper, e vice-versa — só o código de acesso a dados está duplicado, os dados não.

No frontend, cada trilha é exposta em sua própria aba (Ant Design `Tabs`), usando o mesmo componente de CRUD parametrizado pela API que ele consome.

## Arquitetura

```
┌─────────────────────────────── Frontend (React + AntD) ───────────────────────────────┐
│                                                                                          │
│   Tabs: [ Entity Framework ]  [ Dapper ]                                                │
│              │                    │                                                    │
│        ProdutosCrud          ProdutosCrud         (mesmo componente, API diferente)     │
│              │                    │                                                    │
│      GET/POST/PUT/DELETE     GET/POST/PUT/DELETE                                        │
│      /api/produtos-ef        /api/produtos-dapper                                       │
└──────────────│────────────────────│─────────────────────────────────────────────────────┘
               │                    │
┌──────────────▼────────────────────▼──────────────── Backend (ASP.NET Core 8) ──────────┐
│      ProdutosEfController     ProdutosDapperController                                  │
│              │                    │                                                     │
│      IProdutoEfService        IProdutoDapperService                                     │
│              │                    │                                                     │
│      ProdutoEfRepository      ProdutoDapperRepository                                   │
│       (EF Core / LINQ)         (Dapper / SQL puro)                                      │
│              │                    │                                                     │
│              └─────────┬──────────┘                                                     │
└────────────────────────│────────────────────────────────────────────────────────────────┘
                         ▼
                 MySQL 8 — tabela `produtos`
                 (docker compose, host port 3308)
```

### Backend — camadas

```
backend/src/
├── CrudAntDesign.Domain          # Entidade Produto (POCO puro, sem dependências)
├── CrudAntDesign.Application      # DTOs, validators (FluentValidation), interfaces e services
├── CrudAntDesign.Infrastructure   # AppDbContext (EF) + DapperConnectionFactory, repositórios das duas trilhas
└── CrudAntDesign.Api              # Program.cs, controllers, appsettings, Swagger
```

### Frontend — features

```
frontend/src/
├── api/              # axiosClient (instância única do Axios)
├── types/            # tipos TypeScript compartilhados (Produto, DTOs)
├── features/produtos/
│   ├── produtosApiFactory.ts   # fábrica que gera um client de API a partir de um basePath
│   ├── produtosEfApi.ts        # client apontando para /api/produtos-ef
│   ├── produtosDapperApi.ts    # client apontando para /api/produtos-dapper
│   ├── ProdutosPage.tsx        # monta as duas abas (Tabs) do AntD
│   ├── ProdutosCrud.tsx        # lógica de listagem/criação/edição/exclusão (recebe a API como prop)
│   ├── ProdutosTable.tsx       # tabela AntD
│   └── ProdutoFormModal.tsx    # modal de criação/edição
├── layouts/MainLayout.tsx       # Layout + Menu lateral do AntD
└── routes/AppRoutes.tsx         # react-router-dom
```

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (para o MySQL)
- Node.js — recomendado **≥ 22.12** (este projeto foi verificado com a v24.13.0 via `nvm use v24.13.0`; o Vite 8 com o bundler Rolldown exige uma versão recente do Node)
- `dotnet-ef` instalado globalmente: `dotnet tool install --global dotnet-ef` (só necessário se for recriar/alterar migrations)

## Como executar

### 1. Configurar as credenciais locais

As senhas do MySQL de desenvolvimento **não ficam versionadas** — cada dev define as suas a partir dos templates:

```bash
cp .env.example .env
cp backend/src/CrudAntDesign.Api/appsettings.Development.json.example backend/src/CrudAntDesign.Api/appsettings.Development.json
```

Edite os dois arquivos e use a **mesma senha** em ambos (`.env` → `MYSQL_PASSWORD`; `appsettings.Development.json` → `Password=` na connection string). Esses dois arquivos ficam no `.gitignore` e não são commitados.

### 2. Subir o MySQL

```bash
docker compose up -d
```

O MySQL fica exposto em `localhost:3308` (porta não-padrão para não colidir com outros containers MySQL que já estejam usando 3306/3307 na máquina). Usuário/senha/banco vêm do arquivo `.env` (veja passo 1).

### 3. Aplicar as migrations do EF Core

```bash
cd backend
dotnet ef database update --project src/CrudAntDesign.Infrastructure --startup-project src/CrudAntDesign.Api
```

Isso cria a tabela `produtos` — usada por **ambas** as trilhas (EF e Dapper).

### 4. Rodar o backend

```bash
dotnet run --project src/CrudAntDesign.Api
```

Ou abra `backend/CrudAntDesign.slnx` no Rider/Visual Studio e rode o projeto `CrudAntDesign.Api`. A API sobe em `http://localhost:5180`, com Swagger em `http://localhost:5180/swagger`.

### 5. Rodar o frontend

```bash
cd frontend
npm install
npm run dev
```

Acesse `http://localhost:5173`.

## Endpoints da API

Ambas as trilhas expõem o mesmo contrato REST, apenas em base paths diferentes:

| Método | EF Core | Dapper | Descrição |
|---|---|---|---|
| GET | `/api/produtos-ef` | `/api/produtos-dapper` | Lista produtos (aceita `?nome=` para filtro) |
| GET | `/api/produtos-ef/{id}` | `/api/produtos-dapper/{id}` | Busca um produto por id |
| POST | `/api/produtos-ef` | `/api/produtos-dapper` | Cria um produto |
| PUT | `/api/produtos-ef/{id}` | `/api/produtos-dapper/{id}` | Atualiza um produto |
| DELETE | `/api/produtos-ef/{id}` | `/api/produtos-dapper/{id}` | Remove um produto |
| GET | `/api/produtos-ef/{id}/historico` | `/api/produtos-dapper/{id}/historico` | Lista o histórico de criação/edição do produto |

A documentação interativa (Swagger) fica em `http://localhost:5180/swagger` com o backend rodando.

## Dapper vs Entity Framework neste projeto

Mesma operação, duas implementações — ambas contra a tabela `produtos`:

**Buscar todos (com filtro opcional por nome) — EF Core** (`ProdutoEfRepository.cs`):
```csharp
var query = _context.Produtos.AsQueryable();
if (!string.IsNullOrWhiteSpace(nome))
    query = query.Where(p => p.Nome.Contains(nome));
return await query.OrderBy(p => p.Nome).ToListAsync();
```

**Mesma operação — Dapper** (`ProdutoDapperRepository.cs`):
```csharp
const string sql = """
    SELECT Id, Nome, Descricao, Preco, Estoque, Categoria, CriadoEm
    FROM produtos
    WHERE (@Nome IS NULL OR Nome LIKE CONCAT('%', @Nome, '%'))
    ORDER BY Nome
    """;
using var connection = _connectionFactory.CreateConnection();
return await connection.QueryAsync<Produto>(sql, new { Nome = nome });
```

| | Entity Framework Core | Dapper |
|---|---|---|
| O que você escreve | LINQ sobre o `DbSet<Produto>` | SQL puro, parametrizado |
| Mapeamento objeto↔tabela | Automático, via `DbContext`/migrations | Manual — os nomes das colunas no `SELECT` precisam casar com as propriedades do objeto |
| Rastreamento de mudanças | Sim (`ChangeTracker`) — `Update`/`Remove` funcionam sobre a entidade | Não existe — cada operação é uma instrução SQL explícita (`UPDATE`, `DELETE`) |
| Curva de aprendizado inicial | Menor para CRUDs simples | Exige conhecer SQL e os detalhes do dialeto (aqui, MySQL) |
| Controle fino sobre a query gerada | Médio — o LINQ é traduzido pelo provider | Total — é exatamente o SQL escrito |
| Migrations / versionamento de schema | Sim, integrado (`dotnet ef migrations`) | Não — schema é gerenciado fora do Dapper |
| Onde normalmente compensa | CRUDs e regras de negócio com muitas relações | Queries de leitura complexas/performance-críticas, relatórios |

Não há "vencedor" absoluto — o projeto existe justamente para comparar as duas abordagens no mesmo cenário e mesma tabela.

## Limitações conhecidas (intencionais)

Este é um projeto de estudo, não um sistema de produção. Fora de escopo de propósito:

- Sem autenticação/autorização
- Sem testes automatizados
- Paginação simples, feita no cliente
- Sem cache, rate limiting ou observabilidade

## Aprendendo React e Ant Design

Para uma introdução a React, Vite, Ant Design e TypeScript usando este projeto como referência prática, veja [frontend/README.md](frontend/README.md).

## Licença

Projeto de estudo, distribuído sob a licença [MIT](LICENSE).
