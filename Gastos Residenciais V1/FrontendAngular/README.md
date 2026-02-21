# Gastos Residenciais - Frontend Angular

Frontend em **Angular** do sistema de Gastos Residenciais, em paralelo ao frontend React. Utiliza a mesma API .NET (backend) em `http://localhost:5091/api`.

## Pré-requisitos

- Node.js 18+
- npm

## Como rodar

1. **Instalar dependências** (se ainda não fez):
   ```bash
   npm install
   ```

2. **Subir o backend** (na pasta do projeto, em outro terminal):
   ```bash
   cd Backend/GastosResidenciais.Api
   dotnet run
   ```

3. **Subir o frontend Angular**:
   ```bash
   npm start
   ```
   Ou: `ng serve`

4. Acesse: **http://localhost:4200**

## Testes Automatizados

Execute:

```bash
npm test -- --watch=false --browsers=ChromeHeadless
```

## Funcionalidades

- **Pessoas**: cadastro, edição e exclusão (nome e idade).
- **Categorias**: cadastro, edição e exclusão (nome e tipo Receita/Despesa).
- **Transações**: cadastro, edição e exclusão (descrição, valor, pessoa, categoria, tipo, data). Menores de 18 anos só podem registrar despesas.
- **Relatório Pessoas**: totais por pessoa (saldo).
- **Relatório Categorias**: totais por categoria.

## Estrutura

- `src/app/models` – interfaces (Pessoa, Categoria, Transacao, etc.)
- `src/app/services/api.service.ts` – cliente HTTP da API
- `src/app/pages` – páginas (pessoas, categorias, transacoes, relatorios)
- `src/app/components` – loading-spinner, confirm-modal
- `src/app/pipes` – currencyFormat

## Porta

- Angular (este frontend): **4200**
- React (frontend alternativo): **5173**
- Backend API: **5091**
