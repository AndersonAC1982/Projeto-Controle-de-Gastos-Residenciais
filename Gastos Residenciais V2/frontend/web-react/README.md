# Frontend React V2

Frontend de referencia da nova arquitetura.

## Requisitos

- Node.js 18+
- API V2 rodando em `http://localhost:5191`

## Executar

```powershell
npm install
npm run dev
```

App: `http://localhost:5273`

## Configuracao opcional

Voce pode sobrescrever a URL da API:

```powershell
$env:VITE_API_BASE_URL="http://localhost:5191/api"
npm run dev
```

## Build

```powershell
npm run build
```

## Testes Automatizados

```powershell
npm test
```
