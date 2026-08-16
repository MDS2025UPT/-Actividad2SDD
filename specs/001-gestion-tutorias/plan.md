# Plan de Implementacion: Gestion Integral de Tutorias Universitarias

**Branch**: `001-gestion-tutorias` | **Fecha**: 2026-08-15 | **Spec**: [spec.md](spec.md)

## Resumen

Se construira una aplicacion web monolitica modular para administrar tutorias universitarias. Una
sola aplicacion servira vistas Razor y la API REST; ambas invocaran los mismos casos de uso de
Application. La primera entrega cubre los flujos P1 antes de capacidades P2, sin integraciones ni
infraestructura distribuida.

La autorizacion de coordinadores se limita a sus programas asignados, conforme a la especificacion
aprobada. Esta decision prevalece sobre el supuesto contradictorio incluido en la entrada tecnica.

## Contexto Tecnico

**Lenguaje/Version**: C# con nullable habilitado, .NET 10 y ASP.NET Core 10.

**Dependencias principales**: ASP.NET Core MVC, Razor Views, Bootstrap 5, ASP.NET Core Identity,
Entity Framework Core 10, SQLite, OpenAPI/Swagger y xUnit.

**Almacenamiento**: SQLite mediante un unico contexto de datos; archivos de evidencia fuera de
`wwwroot`.

**Pruebas**: xUnit, pruebas unitarias, integracion con `WebApplicationFactory` y SQLite temporal.

**Plataforma objetivo**: Aplicacion web server-rendered para las dos versiones recientes de Chrome,
Edge y Firefox, adaptable desde 360 px.

**Tipo de proyecto**: Aplicacion web monolitica modular.

**Metas de rendimiento**: 95 % de consultas en menos de dos segundos; reportes de hasta 50,000
registros en menos de diez segundos.

**Restricciones**: interfaz en espanol, WCAG 2.1 AA en vistas principales, UTC en almacenamiento,
zona horaria institucional configurable, CSV UTF-8 con BOM y sin funcionalidades fuera del MVP.

**Escala inicial**: Una universidad, cuatro roles, datos centralizados y reportes filtrados.

## Verificacion de la Constitucion

| Principio | Aplicacion en el plan | Estado |
| --- | --- | --- |
| Simplicidad | Monolito, un contexto, EF Core directo, sin repositorios genericos, MediatR ni SPA. | Cumple |
| Mantenibilidad | Cuatro proyectos con dependencias unidireccionales y casos de uso por funcionalidad. | Cumple |
| Experiencia de usuario | Vistas Razor, menu por rol, flujo de cita en cinco pasos, mensajes y formularios accesibles. | Cumple |
| Seguridad | Identity con cookies, autorizacion por rol y recurso, archivos protegidos y secretos externos. | Cumple |
| Calidad | Pruebas de reglas, integracion, permisos y concurrencia; cobertura critica minima de 80 %. | Cumple |
| Trazabilidad | La especificacion, requisitos, contrato y escenarios de quickstart se vinculan a los casos de uso. | Cumple |

No hay violaciones que requieran seguimiento de complejidad.

## Estructura del Proyecto

### Documentacion de esta funcionalidad

```text
specs/001-gestion-tutorias/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
└── contracts/openapi.yaml
```

### Codigo fuente planificado

```text
TutoriasUniversitarias.sln
src/
├── Tutorias.Domain/
│   ├── Common/ Entities/ Enums/ Rules/ Exceptions/
├── Tutorias.Application/
│   ├── Abstractions/ Common/ DTOs/ Features/ Validation/
│   └── DependencyInjection.cs
├── Tutorias.Infrastructure/
│   ├── Identity/ Persistence/ Configurations/ Migrations/ Seed/
│   ├── Files/ Reporting/ Auditing/ Time/
│   └── DependencyInjection.cs
└── Tutorias.Web/
    ├── Controllers/ Api/V1/ Authorization/ Models/ Views/
    ├── ViewComponents/ wwwroot/ Middleware/ Extensions/
    └── Program.cs
├── Tutorias.Domain.Tests/
├── Tutorias.Application.Tests/
└── Tutorias.IntegrationTests/
docs/decisions/
```

**Decision de estructura**: Domain no depende de otros proyectos. Application depende de Domain.
Infrastructure depende de Application y Domain. Web depende de Application e Infrastructure. MVC y
API son adaptadores del mismo conjunto de casos de uso; no acceden al contexto de datos.

## Estrategia de Implementacion

1. Crear la solucion, proyectos, configuracion, Identity, contexto, manejo de errores y pruebas base.
2. Implementar roles, usuarios, programas, periodos, estudiantes y tutores.
3. Implementar disponibilidad, agenda y consulta de horarios.
4. Implementar citas: folio, solicitud, confirmacion, cancelacion, reprogramacion y asistencia.
5. Implementar tutorias, acuerdos e historial.
6. Implementar justificaciones y evidencia autorizada.
7. Implementar indicadores, reportes y exportacion CSV.
8. Completar paneles por rol, accesibilidad, auditoria, respaldo, documentacion y pruebas.

## Decisiones Operativas

- Los instantes usan `DateTimeOffset` en UTC; periodos y compromisos usan fecha sin hora, y la
  disponibilidad recurrente usa hora sin fecha. La conversion para pantalla usa `TimeZoneId` de la
  institucion fuera del dominio.
- La solicitud y reprogramacion se realizan en una transaccion. Un intervalo entra en conflicto si
  `inicioSolicitado < finExistente` y `finSolicitado > inicioExistente`, considerando como activas
  `Solicitada`, `Confirmada` y `Reprogramada`.
- La solicitud valida periodo activo, fecha dentro del periodo, intervalo de 30 minutos en un mismo
  dia y al menos 24 horas de anticipacion. Los horarios publicados aplican las mismas reglas.
- La configuracion inicial debe incluir un periodo academico activo; sin este catalogo no se permite
  crear citas aunque existan tutores y disponibilidad.
- Toda operacion de tutor valida en Application que el recurso pertenece al tutor autenticado; la
  interfaz nunca es la unica barrera de autorizacion.
- El folio visible `TUT-AAAA-SECUENCIA` se genera en transaccion mediante una secuencia anual y nunca
  se reutiliza.
- La logica de estado, anticipacion, cancelacion y transiciones reside en Domain. Application valida
  solicitudes, autorizacion contextual y coordina persistencia.
- Las consultas de lectura proyectan solo lo necesario, usan paginacion y no seguimiento cuando
  corresponda. Las agregaciones de indicadores se ejecutan en la base de datos.
- SQLite no admite ordenar `DateTimeOffset` desde EF Core. Historial y agenda filtran en la base y
  ordenan en memoria antes de paginar; esta excepcion se debe medir antes de adoptarla en consultas
  de gran volumen.

## Calidad, Seguridad y Riesgos

- Identity aplica bloqueo temporal tras cinco intentos fallidos, cookies HttpOnly, Secure en
  produccion, SameSite Lax y cierre de sesiones de usuarios inactivos. No hay registro publico ni JWT.
- API usa `/api/v1`, JSON, Problem Details con `traceId`, paginacion y codigos HTTP definidos en el
  contrato. Formularios usan anti-forgery; Swagger se restringe o deshabilita en produccion.
- Los formularios MVC usan un filtro global para presentar reglas de negocio como alertas visibles;
  la API conserva Problem Details y no revela detalles internos.
- Evidencias solo admiten PDF, JPG y PNG de hasta 5 MB, con extension, contenido y firma basica cuando
  aplique. Se almacenan con nombre interno fuera de `wwwroot` y se descargan mediante autorizacion.
- SQLite se valida con pruebas simultaneas. Si la evidencia demuestra concurrencia o volumen
  insuficiente, se documentara la migracion futura a SQL Server o PostgreSQL sin cambiar Domain.
- Auditoria y registros estructurados incluyen UTC, resultado, usuario, entidad y `traceId`, sin
  secretos, tokens, contrasenas ni contenido de archivos.

## Inicio Administrativo

La pagina de inicio del administrador DEBE funcionar como panel de navegacion central. Debe mostrar
accesos directos a todas las funciones autorizadas para ese rol, incluidos usuarios, estudiantes,
tutores, programas, periodos, auditoria e indicadores cuando esten disponibles. El menu y el panel
NO DEBEN mostrar acciones que el administrador no tenga autorizadas ni sustituir la autorizacion del
servidor.

La ruta del panel DEBE requerir una sesion autenticada con el rol `Administrador` en el servidor. Un
usuario no autenticado DEBE ser dirigido al inicio de sesion y un usuario de otro rol DEBE recibir una
respuesta de acceso denegado.

El tutor DEBE iniciar en un panel propio con accesos a la agenda y a la configuracion de
disponibilidad. Ambos accesos requieren el rol Tutor en el servidor.

El menu compartido DEBE incluir un boton visible de cierre de sesion para todo usuario autenticado.
La accion DEBE invalidar la cookie de sesion y redirigir al inicio de sesion.

## Revalidacion Posterior al Diseno

El modelo, contrato y guia de validacion mantienen el alcance de la especificacion: no agregan
integraciones externas, mensajeria, IA, pagos, videollamadas ni aplicacion movil. El plan conserva
las reglas en una unica capa de negocio y no introduce abstracciones innecesarias.
