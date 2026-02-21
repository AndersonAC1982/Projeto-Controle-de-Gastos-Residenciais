# Gastos Residenciais V2

Estrutura paralela criada para evoluir a arquitetura sem alterar os projetos originais.

Frontend oficial recomendado para o V2: Angular.

## Objetivo

- Centralizar regras de negocio no backend.
- Padronizar contratos de API para qualquer frontend.
- Organizar backend em camadas separadas.

## Estrutura

- `backend/`
  - `src/GastosResidenciais.Domain`: entidades e enum de dominio.
  - `src/GastosResidenciais.Application`: DTOs, interfaces e servicos de negocio.
  - `src/GastosResidenciais.Infrastructure`: EF Core + SQLite + repositorios.
  - `src/GastosResidenciais.Api`: controllers, middleware, DI e bootstrap.
- `frontend/web-angular/`
  - Frontend oficial do V2 (recomendado) consumindo a API V2.
- `frontend/web-react/`
  - Frontend paralelo para referencia e comparacao.

## Portas

- API V2: `http://localhost:5191`
- Frontend Angular V2: `http://localhost:4200`
- Frontend React V2 (paralelo): `http://localhost:5273`

## Como rodar

1. Backend V2

```powershell
cd backend\src\GastosResidenciais.Api
dotnet run
```

2. Frontend V2 oficial (Angular)

```powershell
cd frontend\web-angular
npm install
npm start
```

3. Frontend React V2 (paralelo)

```powershell
cd frontend\web-react
npm install
npm run dev
```

## Executavel Windows (Angular + Backend)

Gerar pacote executavel unico (frontend Angular embutido no backend):

```powershell
cd "Gastos Residenciais V2"
.\gerar-executavel-v2-angular.ps1
```

Saida:

- `release\GastosResidenciaisV2-Angular-win-x64\GastosResidenciais.Api.exe`
- `release\GastosResidenciaisV2-Angular-win-x64\iniciar-v2-angular.bat`

Para iniciar a aplicacao final, execute:

```powershell
cd "release\GastosResidenciaisV2-Angular-win-x64"
.\iniciar-v2-angular.bat
```

## Regra de negocio no backend

- Menor de 18 anos nao pode registrar receita.
- Categoria deve ter o mesmo tipo da transacao.
- Nome de categoria e unico.
- Excluir pessoa remove transacoes em cascata.
- Categoria com transacoes nao pode ser excluida.

## Build validado

- `dotnet build backend/GastosResidenciaisV2.sln`
- `npm run build` em `frontend/web-angular`
- `npm run build` em `frontend/web-react`

## Testes automatizados

- Backend:
  - `dotnet test backend/GastosResidenciaisV2.sln`
- Frontend Angular:
  - `cd frontend/web-angular`
  - `npm test -- --watch=false --browsers=ChromeHeadless`
- Frontend React:
  - `cd frontend/web-react`
  - `npm test`
