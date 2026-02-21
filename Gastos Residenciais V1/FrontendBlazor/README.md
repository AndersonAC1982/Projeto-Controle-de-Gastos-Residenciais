# Gastos Residenciais - Frontend Blazor

Frontend em **Blazor WebAssembly** do sistema de Gastos Residenciais, em paralelo aos frontends React e Angular. Utiliza a mesma API .NET em `http://localhost:5091/api`.

## Pré-requisitos

- .NET 8 SDK

## Como rodar

1. **Subir o backend** (em outro terminal):
   ```bash
   cd Backend/GastosResidenciais.Api
   dotnet run
   ```

2. **Subir o frontend Blazor**:
   ```bash
   cd FrontendBlazor
   dotnet run
   ```

3. Acesse: **http://localhost:5000** (ou a porta exibida no terminal)

## Testes Automatizados

Foi criado o projeto `FrontendBlazor.Tests` com testes de regras de mascara/moeda.

Para executar:

```bash
cd FrontendBlazor.Tests
dotnet test
```

## Funcionalidades

- **Pessoas**: cadastro, edição e exclusão (nome e idade).
- **Categorias**: cadastro, edição e exclusão (nome e tipo Receita/Despesa).
- **Transações**: cadastro, edição e exclusão (descrição, valor, pessoa, categoria, tipo, data). Menores de 18 anos só podem registrar despesas.
- **Relatório Pessoas**: totais por pessoa (saldo).
- **Relatório Categorias**: totais por categoria.

## Estrutura

- `Models/` – Pessoa, Categoria, Transacao, relatórios
- `Services/` – ApiService, Masks (moeda)
- `Shared/` – LoadingSpinner, ConfirmModal
- `Pages/` – Pessoas, Categorias, Transacoes, RelatoriosPessoas, RelatoriosCategorias
- `Layout/` – MainLayout com navegação

## Portas

- Blazor (este frontend): **5000** (configurável em `Properties/launchSettings.json`)
- React: **5173**
- Angular: **4200**
- Backend API: **5091**

## CORS

O backend já está configurado com `AllowAnyOrigin()`, então o Blazor em outra porta consegue chamar a API sem alterações.
