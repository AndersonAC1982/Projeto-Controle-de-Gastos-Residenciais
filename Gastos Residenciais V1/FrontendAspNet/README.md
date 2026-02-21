# Frontend ASP.NET MVC - Gastos Residenciais

Frontend em **ASP.NET Core MVC (.NET 8)** para o sistema de Gastos Residenciais, usando o mesmo backend da pasta `Backend`.

## Requisitos

- .NET SDK 8
- Backend rodando em `http://localhost:5091`

## Como executar

1. Suba a API:

```bash
cd Backend/GastosResidenciais.Api
dotnet run
```

2. Em outro terminal, suba o frontend ASP.NET:

```bash
cd FrontendAspNet
dotnet run
```

3. Acesse no navegador a URL exibida no terminal (perfil `http` padrao: `http://localhost:5027`).

## Testes Automatizados

Foi criado o projeto `FrontendAspNet.Tests` com testes de validacao dos formularios.

Para executar:

```bash
cd FrontendAspNet.Tests
dotnet test
```

## Funcionalidades

- Pessoas: listar, criar, editar e excluir
- Categorias: listar, criar, editar e excluir
- Transacoes: listar, criar, editar e excluir
- Regra de menor de idade: bloqueia receita para pessoas com menos de 18 anos
- Filtro de categorias por tipo na tela de transacoes
- Relatorios:
  - Totais por pessoa
  - Totais por categoria

## Configuracao de API

O endpoint base esta em `appsettings.json`:

```json
"BackendApi": {
  "BaseUrl": "http://localhost:5091/api/"
}
```

Se o backend estiver em outra porta, ajuste esse valor.
