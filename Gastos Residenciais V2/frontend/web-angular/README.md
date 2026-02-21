# Frontend Angular V2

Frontend Angular paralelo do V2, consumindo a API via `/api` (proxy para `http://localhost:5191` no modo desenvolvimento).

## Requisitos

- Node.js 18+
- npm
- Backend V2 rodando

## Como executar

```powershell
npm install
npm start
```

App: `http://localhost:4200`

## Build

```powershell
npm run build
```

## Testes Automatizados

```powershell
npm test -- --watch=false --browsers=ChromeHeadless
```
