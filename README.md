# Digital Banking

API para crear clientes y cuentas bancarias, hacer depósitos y retiros, y consultar el saldo y el historial de una cuenta.

Hecha con .NET 10, Minimal APIs, EF Core y SQLite.

## Cómo ejecutarlo

Solo necesitas el [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
git clone https://github.com/mateyr/digital-banking.git
cd digital-banking
dotnet run --project src/Web.Api
```

Luego abre <http://localhost:5062/scalar> para probar los endpoints desde el navegador.

La base de datos se crea sola al iniciar la API.

## Pruebas unitarias

```bash
dotnet test
```

## Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| `POST` | `/customers` | Crear un cliente |
| `POST` | `/accounts` | Crear una cuenta |
| `GET` | `/accounts/{accountNumber}/balance` | Consultar el saldo |
| `POST` | `/accounts/{accountNumber}/deposits` | Depositar |
| `POST` | `/accounts/{accountNumber}/withdrawals` | Retirar |
| `GET` | `/accounts/{accountNumber}/transactions` | Consultar el historial |

## Estructura

| Proyecto | Contenido |
|---|---|
| `src/Domain` | Entidades y reglas de negocio |
| `src/Application` | Casos de uso |
| `src/Infrastructure` | Base de datos |
| `src/Web.Api` | Endpoints y manejo de errores |
| `tests/UnitTests` | Pruebas unitarias |

## Limitaciones

El formato `ACC-YYYYMMDD-XXXX` tiene 4 dígitos al final, así que permite hasta 10,000 cuentas por día.
