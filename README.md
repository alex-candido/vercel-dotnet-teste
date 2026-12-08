# vercel-dotnet-teste

Modelo de app stateless na Vercel: **ASP.NET Core 10 (minimal API)** + **Vue 3 (Vite)** + **Postgres (Neon)**, num projeto só.

| Pasta | O que é | Como roda na Vercel |
|---|---|---|
| `backend/` | minimal API (`Program.cs`) com Entity Framework Core + Npgsql | Container Runtime, pelo `backend/Dockerfile` (beta) |
| `frontend/` | Vue 3 + Vite, sem SSR | nativo (framework `vite`) |
| `vercel.json` | `/api/(.*)` vai para o .NET; o resto, para o Vue (com fallback para o `index.html`) | services (beta) |

Rotas de exemplo: `GET /api/status`, `GET /api/hello?nome=...` e `POST /api/visitas` (grava no banco).

## Variáveis de ambiente (projeto na Vercel)

Só as da integração do Neon: `PGHOST_UNPOOLED` (ou `PGHOST`), `PGDATABASE`, `PGUSER` e `PGPASSWORD`. O Npgsql não lê URL (`postgres://...`), então a conexão é montada a partir delas em `Database.ConnectionString()`, com `SSL Mode=Require` e no máximo 3 conexões.

As migrations do EF rodam sozinhas a cada subida (`Database.Migrate()` no `Program.cs`).

## Rodar e gerar migrations sem instalar o .NET

```bash
cd backend
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -v "$PWD":/src -w /src mcr.microsoft.com/dotnet/sdk:10.0 \
  sh -c "dotnet tool install --tool-path /tmp/t dotnet-ef --version 10.0.15 && dotnet restore && /tmp/t/dotnet-ef migrations add NomeDaMigration"
docker build -t api . && docker run -p 8080:8080 -e PGHOST=... -e PGUSER=... -e PGPASSWORD=... -e PGDATABASE=... api
cd ../frontend && bun install && bun run dev   # repassa /api para http://localhost:8080
```

## Usar como ponto de partida

1. Copie a pasta, troque o nome no `README` e no `/api/status` do `Program.cs`.
2. Crie o repositório no GitHub e importe na Vercel (New Project → Import).
3. Ligue um banco Neon ao projeto.

Vale para apps **stateless**: nada guardado no disco ou na memória da instância. `IHostedService`, filas em memória, uploads em disco e sessão em memória precisam de alternativas (Daemons/Queues, Blob, sessão no banco ou token).

**Versões:** .NET 10 (LTS). Os pacotes `11.x` do EF/Npgsql exigem .NET 11, por isso ficam fixos em `10.0.x`.
