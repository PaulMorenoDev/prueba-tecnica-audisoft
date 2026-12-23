# Gestión de notas

Prueba técnica .NET para AudiSoft Consulting SAS. Aplicación web para administrar
estudiantes, profesores y notas, con una API REST en ASP.NET Core, una interfaz en
Angular y una base de datos SQL Server.

## Funcionalidades

- Crear, consultar, editar y eliminar estudiantes, profesores y notas.
- Paginación, búsqueda y orden resueltos en la base de datos.
- Alerta de éxito en cada acción y confirmación antes de eliminar.
- Filtros de notas por estudiante y por profesor.
- Página de inicio con totales, promedio general y mejores promedios.
- Notas entre 0,0 y 5,0, validadas en el formulario, en la API y en la base de datos.
- Aviso claro al intentar eliminar una persona que tiene notas registradas.
- Documentación interactiva de la API con Swagger.

## Requisitos

| Herramienta | Versión |
| --- | --- |
| .NET SDK | 10 o superior |
| Node.js | 24.15 o superior, de la rama 24 |
| SQL Server | Cualquier edición con autenticación de Windows |

## Instalación

Ejecuta los comandos en PowerShell desde la raíz del proyecto.

### 1. Conexión a la base de datos

La API usa la instancia `localhost` y la base `AudiSoftNotasDB`. Si tu instancia es
otra, por ejemplo SQL Express, cambia `ConnectionStrings:NotasDb` en
`backend/AudiSoft.Notas.Api/appsettings.json` o define esta variable antes de iniciar:

```powershell
$env:ConnectionStrings__NotasDb = 'Server=.\SQLEXPRESS;Database=AudiSoftNotasDB;Trusted_Connection=True;TrustServerCertificate=True;'
```

### 2. API

```powershell
dotnet run --project backend/AudiSoft.Notas.Api --launch-profile http
```

Al iniciar en desarrollo, la API crea la base con las migraciones de Entity Framework
y carga datos ficticios si está vacía. Para iniciar sin esos datos, cambia
`CargarDatosEjemplo` a `false` en `appsettings.Development.json`.

- API: <http://localhost:5120/api>
- Swagger: <http://localhost:5120/swagger>

**Alternativa con scripts SQL:** ejecuta en SQL Server Management Studio
`database/01_CrearBaseDatos.sql` y, si quieres datos de ejemplo,
`database/02_DatosEjemplo.sql`. Son compatibles con las migraciones: la API reconoce
que la base ya existe.

### 3. Interfaz web

En otra terminal, desde la raíz:

```powershell
cd frontend
npm ci
npm start
```

Abre <http://127.0.0.1:4200>. Angular redirige `/api` a la API mediante
`frontend/proxy.conf.json`.

## API REST

`{recurso}` es `estudiantes`, `profesores` o `notas`.

| Método | Ruta | Descripción | Respuestas |
| --- | --- | --- | --- |
| GET | `/api/{recurso}` | Lista paginada | 200, 400 |
| GET | `/api/{recurso}/{id}` | Consulta por id | 200, 404 |
| POST | `/api/{recurso}` | Crea | 201, 400 |
| PUT | `/api/{recurso}/{id}` | Actualiza | 200, 400, 404 |
| DELETE | `/api/{recurso}/{id}` | Elimina | 204, 404, 409 |
| GET | `/api/estudiantes/opciones` | Id y nombre para listas desplegables | 200 |
| GET | `/api/profesores/opciones` | Id y nombre para listas desplegables | 200 |
| GET | `/api/resumen` | Indicadores de la página de inicio | 200 |

El código 409 indica que un estudiante o profesor tiene notas y no se puede eliminar.

Parámetros de las listas: `pagina`, `tamanoPagina` (máximo 100), `buscar`, `ordenarPor`
y `descendente`. Las notas admiten también `idEstudiante` e `idProfesor`.

```http
GET /api/notas?idEstudiante=3&ordenarPor=valor&descendente=true&pagina=1&tamanoPagina=5
```

```json
{ "nombre": "Parcial 1 - Cálculo", "idProfesor": 1, "idEstudiante": 3, "valor": 4.5 }
```

## Base de datos

| Tabla | Columnas |
| --- | --- |
| Estudiante | id, nombre |
| Profesor | id, nombre |
| Nota | id, nombre, idProfesor, idEstudiante, valor |

- `FK_Nota_Profesor` y `FK_Nota_Estudiante` son las llaves foráneas, sin borrado en cascada.
- `CK_Nota_Valor` limita el valor entre 0 y 5.
- La búsqueda no distingue mayúsculas ni tildes: «sofia» encuentra «Sofía».

## Estructura

```text
backend/AudiSoft.Notas.Api/
  Controllers/    Rutas HTTP
  Servicios/      Consultas y reglas de negocio
  Data/           Contexto de EF Core, migraciones y datos de ejemplo
  Dtos/           Contratos de entrada y salida
  Errores/        Manejo global de errores (ProblemDetails)
  Validaciones/   Validación del valor de la nota
backend/AudiSoft.Notas.Tests/   Pruebas de la API
database/                       Scripts SQL
frontend/src/app/
  core/           Acceso a la API, alertas y estado de las tablas
  shared/         Ventana modal, paginador, alertas y orden de columnas
  pages/          Inicio, personas (estudiantes y profesores) y notas
```

## Pruebas

```powershell
dotnet test
```

```powershell
cd frontend
npm test -- --watch=false
```

Las pruebas de la API usan SQLite en memoria, así que no modifican SQL Server.
