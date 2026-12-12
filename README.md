# dotnet-clean-template

API de tareas en **.NET 10** que sirve como **plantilla base de Clean Architecture**. El objetivo no es la funcionalidad: es mostrar cómo se ordena un proyecto para que crezca sin enredarse.

[![CI](https://github.com/rockyet12/dotnet-clean-template/actions/workflows/ci.yml/badge.svg)](https://github.com/rockyet12/dotnet-clean-template/actions/workflows/ci.yml)
![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![License](https://img.shields.io/badge/license-MIT-22C55E)

---

## Qué demuestra

- **Separación de capas** con dependencias que siempre apuntan hacia adentro.
- **Reglas de negocio en el dominio**, no en endpoints ni en controladores.
- **Puertos y adaptadores**: la aplicación no sabe que existe EF Core.
- **Casos de uso explícitos**, un handler por operación.
- **Tests unitarios** del dominio y los casos de uso con dobles en memoria.
- **Tests de integración** HTTP reales sobre una base SQLite temporal.
- **Errores consistentes** con `ProblemDetails`.
- **CI** que compila, testea y verifica el formato en cada push y PR.
- **Migraciones** versionadas y aplicación automática solo en desarrollo.

---

## Arquitectura

```
src/
├── CleanTemplate.Domain          # Entidades y reglas de negocio. Sin dependencias.
├── CleanTemplate.Application     # Casos de uso + puertos (interfaces).
├── CleanTemplate.Infrastructure  # EF Core / SQLite. Implementa los puertos.
└── CleanTemplate.Api             # Endpoints, DI y arranque.

tests/
├── CleanTemplate.UnitTests       # Dominio y handlers con dobles en memoria.
└── CleanTemplate.IntegrationTests# HTTP real con WebApplicationFactory.
```

Regla de dependencias:

```
Api ──▶ Infrastructure ──▶ Application ──▶ Domain
 │                              │             ▲
 └──────────────────────────────┴─────────────┘
```

- `Domain` no referencia ningún proyecto.
- `Application` conoce `Domain` y define interfaces (`ITaskRepository`, `IUnitOfWork`, `IClock`).
- `Infrastructure` implementa esas interfaces con EF Core.
- `Api` es el *composition root*: cablea todo y expone HTTP.

Si mañana cambia la base de datos, se toca `Infrastructure`. Si cambia una regla, se toca `Domain`. La API no necesita enterarse.

---

## Cómo correr

Requisitos: **.NET SDK 10**.

```bash
git clone https://github.com/rockyet12/dotnet-clean-template.git
cd dotnet-clean-template

dotnet restore
dotnet run --project src/CleanTemplate.Api
```

La API queda en **http://localhost:5181**:

- Scalar (OpenAPI interactivo): <http://localhost:5181/scalar/v1>
- Health check: <http://localhost:5181/health>

En desarrollo, la base `cleantemplate.db` se crea y migra automáticamente al iniciar.

### Probar con curl

```bash
# Crear una tarea
curl -i -X POST http://localhost:5181/api/tasks \
  -H "Content-Type: application/json" \
  -d '{"title":"Comprar pan","description":"Ir al almacén"}'

# Listar
curl -i http://localhost:5181/api/tasks

# Listar solo pendientes
curl -i "http://localhost:5181/api/tasks?completed=false"

# Completar
curl -i -X POST http://localhost:5181/api/tasks/<id>/complete

# Borrar
curl -i -X DELETE http://localhost:5181/api/tasks/<id>
```

---

## Endpoints

| Método | Ruta | Descripción | Respuestas |
| --- | --- | --- | --- |
| `POST` | `/api/tasks` | Crea una tarea | `201`, `400` |
| `GET` | `/api/tasks?completed=` | Lista tareas, con filtro opcional | `200` |
| `GET` | `/api/tasks/{id}` | Obtiene una tarea | `200`, `404` |
| `POST` | `/api/tasks/{id}/complete` | Marca una tarea como completada | `200`, `400`, `404` |
| `DELETE` | `/api/tasks/{id}` | Elimina una tarea | `204`, `404` |
| `GET` | `/health` | Estado del servicio | `200` |

Un título vacío o demasiado largo viola una regla del dominio y vuelve como `400` con `ProblemDetails`.

---

## Tests

```bash
dotnet test
```

- **19 tests unitarios**: value objects, invariantes del agregado y casos de uso con repositorio en memoria.
- **10 tests de integración**: flujo HTTP completo sobre SQLite temporal, aislada por ejecución.

Los tests de integración reemplazan el `DbContext` en el contenedor de dependencias para no tocar la base de desarrollo. Cada ejecución usa un archivo temporal distinto que se borra al terminar.

---

## Decisiones de diseño

### El dominio valida, no el endpoint

`TaskTitle` es un value object: no existe un título inválido en el sistema. `TaskItem.Complete()` impide completar dos veces la misma tarea. Los endpoints se limitan a traducir HTTP.

### Un handler por caso de uso

`CreateTaskHandler`, `CompleteTaskHandler`, `DeleteTaskHandler`, etc. Cada uno tiene una responsabilidad y un motivo de cambio. Se testean sin base de datos ni servidor.

### Puertos chicos y específicos

La aplicación declara lo que necesita:

```csharp
public interface ITaskRepository
{
    Task<TaskItem?> FindByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<TaskItem>> ListAsync(bool? completed, CancellationToken ct = default);
    Task AddAsync(TaskItem task, CancellationToken ct = default);
    void Remove(TaskItem task);
}
```

EF Core vive detrás de esa interfaz. El handler no menciona `DbContext`.

### Tiempo inyectable

`IClock` permite fijar el tiempo en los tests. Nada de `DateTimeOffset.UtcNow` escondido dentro de la lógica.

### SQLite y fechas

SQLite no ordena por `DateTimeOffset`. La configuración de EF Core convierte las fechas a **ticks UTC (`long`)**, así el `ORDER BY` se resuelve en la base y no en memoria.

### Migraciones explícitas

La migración está versionada en `src/CleanTemplate.Infrastructure/Persistence/Migrations`. En desarrollo se aplica automáticamente al arrancar; en producción debe ser un paso del despliegue.

```bash
# Crear una migración
dotnet ef migrations add NombreDeLaMigracion \
  --project src/CleanTemplate.Infrastructure \
  --startup-project src/CleanTemplate.Api \
  --output-dir Persistence/Migrations

# Aplicarla manualmente
dotnet ef database update \
  --project src/CleanTemplate.Infrastructure \
  --startup-project src/CleanTemplate.Api
```

### Calidad automatizada

- **Central Package Management** (`Directory.Packages.props`): una sola versión por paquete en toda la solución.
- **Warnings como errores** y analizadores del SDK activos.
- **`dotnet format --verify-no-changes`** en CI.
- **Dependabot** para NuGet y GitHub Actions.

---

## Usar como plantilla

Este repositorio está marcado como *template*. Dos opciones:

1. En GitHub: **Use this template → Create a new repository**.
2. Con GitHub CLI:

```bash
gh repo create mi-proyecto --template rockyet12/dotnet-clean-template --public --clone
cd mi-proyecto
```

Para adaptarlo a tu dominio:

1. Renombrá los proyectos y el namespace `CleanTemplate`.
2. Reemplazá `TaskItem` por tu agregado y sus reglas.
3. Ajustá `AppDbContext`, la configuración de EF y generá una migración nueva.
4. Cambiá los endpoints por los de tu API.
5. Actualizá el README y el nombre de la solución.

---

## Stack

| Área | Tecnología |
| --- | --- |
| API | ASP.NET Core 10 · Minimal APIs |
| Datos | EF Core 10 · SQLite |
| Documentación | OpenAPI + Scalar |
| Tests | xUnit · `Microsoft.AspNetCore.Mvc.Testing` |
| Calidad | analyzers del SDK · `dotnet format` · GitHub Actions |

---

## Licencia

MIT © Roque J. Rivas
