# Backend V2

Backend em camadas para o dominio de gastos residenciais.

## Projetos

- `GastosResidenciais.Domain`: entidades e enum.
- `GastosResidenciais.Application`: servicos e contratos.
- `GastosResidenciais.Infrastructure`: EF Core e repositorios.
- `GastosResidenciais.Api`: endpoints REST.

## Executar

```powershell
cd src\GastosResidenciais.Api
dotnet run
```

Swagger: `http://localhost:5191/swagger`

## Build

```powershell
dotnet build GastosResidenciaisV2.sln
```

## Testes Automatizados

Foi criado o projeto de testes da camada Application:

- `tests/GastosResidenciais.Application.Tests`

Para executar:

```powershell
dotnet test GastosResidenciaisV2.sln
```
