# Banking Transfer API

API REST en .NET 10 para registrar transferencias y administrar beneficiarios de un cliente. Persiste en PostgreSQL y expone la documentación con Swagger.

## Requisitos

- Docker Desktop, o
- .NET 10 SDK y PostgreSQL 12 o superior

## Ejecución con Docker

1. Clonar el repositorio:

```bash
git clone https://github.com/rodrigodanielhilariobautista/banking_transfer.git
cd banking_transfer
```

2. Levantar los servicios:

```bash
docker compose down -v
docker compose up --build
```

Deben quedar en ejecución los contenedores `banking-demo` (PostgreSQL 16) y `banking-api`.

3. Abrir:

- API: http://localhost:5122
- Swagger: http://localhost:5122/swagger
- PostgreSQL: `localhost:5432`, base `banking_demo`, usuario `user`, contraseña `sample`

El cliente de demostración es `cust_demo_01`.

## Ejecución sin Docker

1. Crear la base de datos `banking_demo`.
2. Ejecutar los scripts en este orden:

```bash
psql -d banking_demo -f database/001_schema.sql
psql -d banking_demo -f database/002_seed.sql
```

3. En `Banking.API/appsettings.Development.json`, configurar la cadena de conexión. Ejemplo:

```json
"DefaultConnection": "Host=localhost;Port=5432;Database=banking_demo;Username=user;Password=sample"
```

4. Ejecutar la API:

```bash
cd Banking.API
dotnet build
dotnet run
```

La API queda en http://localhost:5122 y Swagger en http://localhost:5122/swagger.

`database/run_seed.sh` es un atajo para macOS con Homebrew. En otros sistemas conviene ejecutar los dos scripts SQL de forma directa.

## Endpoints

| Método | Ruta | Uso |
| --- | --- | --- |
| GET | `/api/v1/beneficiaries?customerId=` | Lista beneficiarios activos |
| GET | `/api/v1/beneficiaries/{id}?customerId=` | Obtiene un beneficiario |
| POST | `/api/v1/beneficiaries` | Crea un beneficiario |
| PUT | `/api/v1/beneficiaries/{id}` | Actualiza un beneficiario |
| DELETE | `/api/v1/beneficiaries/{id}?customerId=` | Desactiva un beneficiario |
| GET | `/api/v1/transfers?customerId=` | Lista transferencias |
| GET | `/api/v1/transfers/{id}?customerId=` | Obtiene una transferencia |
| POST | `/api/v1/transfers` | Registra una transferencia |

Los errores responden con Problem Details (RFC 7807).

## Decisiones técnicas

1. **Arquitectura por capas.** API, Application, Domain e Infrastructure quedan separados. El dominio no depende del framework ni de la base de datos.
2. **Dapper.** Las consultas SQL se escriben de forma explícita, sin el seguimiento de cambios de Entity Framework.
3. **Idempotencia.** La restricción única `(customer_id, client_request_id)` evita duplicar una transferencia cuando el cliente reintenta la misma petición.
4. **Límite diario.** El tope es 20 000 BOB y 3 000 USD por cuenta y día calendario del servidor. El total se calcula con una suma sobre transferencias completadas del día.
5. **Baja lógica de beneficiarios.** `is_active` conserva el historial. Los inactivos no aparecen en el listado.
6. **Problem Details.** Los errores de la API usan el formato RFC 7807.

La vista `daily_transfer_totals` queda definida en el esquema como consulta de apoyo. El servicio de transferencias no la usa: suma directo sobre la tabla `transfers`.

## Compensaciones

1. **La validación del límite y el alta no van en la misma transacción.** Dos peticiones concurrentes pueden superar el límite diario. Para este demo la probabilidad es baja.
2. **`available_balance` es informativo.** Crear una transferencia no descuenta el saldo de la cuenta.
3. **No hay autenticación.** Cualquier cliente puede consultar cualquier `customerId`. El alcance es la lógica de negocio, no un entorno productivo.
4. **El límite diario no usa bloqueo pesimista.** Se consulta el total y después se inserta, sin `LOCK`.
5. **No hay tests automatizados.** La verificación de este demo es manual.
