# Tareas: Gestion Integral de Tutorias Universitarias

**Entrada**: `spec.md`, `plan.md`, `research.md`, `data-model.md`, `contracts/openapi.yaml` y
`quickstart.md`.

**Pruebas**: obligatorias para reglas de negocio, validaciones, integracion, autorizacion y
concurrencia conforme a la constitucion.

## Fase 1: Configuracion

- [X] T001 Crear solucion y proyectos por capas en `TutoriasUniversitarias.sln` y `src/`
- [X] T002 Configurar referencias entre proyectos en `src/Tutorias.Domain/Tutorias.Domain.csproj`, `src/Tutorias.Application/Tutorias.Application.csproj`, `src/Tutorias.Infrastructure/Tutorias.Infrastructure.csproj` y `src/Tutorias.Web/Tutorias.Web.csproj`
- [X] T003 [P] Crear proyectos de prueba en `tests/Tutorias.Domain.Tests/Tutorias.Domain.Tests.csproj`, `tests/Tutorias.Application.Tests/Tutorias.Application.Tests.csproj` y `tests/Tutorias.IntegrationTests/Tutorias.IntegrationTests.csproj`
- [X] T004 [P] Agregar configuracion local segura de opciones y zona institucional en `src/Tutorias.Web/appsettings.json` y `src/Tutorias.Web/appsettings.Development.json`
- [X] T005 [P] Crear guia de configuracion, migracion y pruebas en `README.md`

## Fase 2: Fundamentos Bloqueantes

- [X] T006 Crear entidades base, enumeraciones de estados y reglas de transicion en `src/Tutorias.Domain/Entities/` y `src/Tutorias.Domain/Enums/`
- [X] T007 Configurar `ApplicationDbContext`, Identity y configuraciones EF Core en `src/Tutorias.Infrastructure/Persistence/ApplicationDbContext.cs` y `src/Tutorias.Infrastructure/Configurations/`
- [X] T008 Crear migracion inicial e indices definidos en `src/Tutorias.Infrastructure/Persistence/Migrations/`
- [X] T009 [P] Configurar Identity, roles, cookies, bloqueo e invalidacion de usuario inactivo en `src/Tutorias.Infrastructure/Identity/` y `src/Tutorias.Web/Program.cs`
- [X] T010 [P] Configurar Problem Details, middleware de excepciones, `traceId` y auditoria estructurada en `src/Tutorias.Web/Middleware/` y `src/Tutorias.Infrastructure/Auditing/`
- [X] T011 [P] Configurar autorizacion por rol, propiedad y programas asignados en `src/Tutorias.Web/Authorization/`
- [X] T012 [P] Configurar OpenAPI, Swagger, paginacion, opciones y registro de dependencias en `src/Tutorias.Web/Extensions/` y `src/Tutorias.Application/DependencyInjection.cs`
- [X] T013 Crear fabrica de pruebas con SQLite temporal, datos aislados y usuario autenticado en `tests/Tutorias.IntegrationTests/CustomWebApplicationFactory.cs`

## Fase 3: HU-01 Iniciar sesion (P1)

**Prueba independiente**: un usuario activo entra al panel de su rol; credenciales invalidas e inactivo no acceden.

- [X] T014 [P] [US1] Crear pruebas de autenticacion, bloqueo y usuario inactivo en `tests/Tutorias.IntegrationTests/Auth/LoginTests.cs`
- [X] T015 [US1] Implementar inicio, cierre y cambio de contrasena en `src/Tutorias.Application/Features/Auth/` y `src/Tutorias.Web/Controllers/AccountController.cs`
- [X] T016 [US1] Crear vistas de acceso, cambio de contrasena y redireccion por rol en `src/Tutorias.Web/Views/Account/` y `src/Tutorias.Web/Views/Home/`

## Fase 4: HU-02 Registrar estudiante (P1)

**Prueba independiente**: un administrador registra un estudiante; correo o matricula duplicados se rechazan.

- [ ] T017 [P] [US2] Crear pruebas de unicidad y autorizacion de estudiantes en `tests/Tutorias.IntegrationTests/Estudiantes/EstudiantesTests.cs`
- [ ] T018 [US2] Implementar caso de uso y validacion de estudiante en `src/Tutorias.Application/Features/Estudiantes/`
- [X] T019 [US2] Crear controlador API, MVC y vistas de estudiantes en `src/Tutorias.Web/Api/V1/EstudiantesController.cs`, `src/Tutorias.Web/Controllers/EstudiantesController.cs` y `src/Tutorias.Web/Views/Estudiantes/`

## Fase 5: HU-03 Registrar tutor (P1)

**Prueba independiente**: un administrador registra tutor con programa y no acepta numero duplicado.

- [ ] T020 [P] [US3] Crear pruebas de registro y unicidad de tutor en `tests/Tutorias.IntegrationTests/Tutores/TutoresTests.cs`
- [ ] T021 [US3] Implementar caso de uso y validacion de tutor en `src/Tutorias.Application/Features/Tutores/`
- [X] T022 [US3] Crear controladores y vistas de tutores en `src/Tutorias.Web/Api/V1/TutoresController.cs`, `src/Tutorias.Web/Controllers/TutoresController.cs` y `src/Tutorias.Web/Views/Tutores/`

## Fase 6: HU-04 Configurar disponibilidad (P1)

**Prueba independiente**: el tutor crea bloque valido y se rechaza uno superpuesto.

- [ ] T023 [P] [US4] Crear pruebas de intervalos y disponibilidad propia en `tests/Tutorias.Domain.Tests/Disponibilidades/DisponibilidadTests.cs`
- [X] T024 [US4] Implementar casos de uso de disponibilidad en `src/Tutorias.Application/Features/Disponibilidades/`
- [X] T025 [US4] Crear API, controlador y vistas de disponibilidad en `src/Tutorias.Web/Api/V1/DisponibilidadesController.cs`, `src/Tutorias.Web/Controllers/DisponibilidadesController.cs` y `src/Tutorias.Web/Views/Disponibilidades/`

## Fase 7: HU-05 Consultar horarios disponibles (P1)

**Prueba independiente**: el estudiante solo observa horarios futuros, activos y libres.

- [ ] T026 [P] [US5] Crear pruebas de filtrado de horarios disponibles en `tests/Tutorias.IntegrationTests/Disponibilidades/HorariosDisponiblesTests.cs`
- [X] T027 [US5] Implementar consulta de horarios en `src/Tutorias.Application/Features/Disponibilidades/ConsultarHorariosDisponibles/`
- [X] T028 [US5] Crear API y vista de consulta de horarios en `src/Tutorias.Web/Api/V1/TutoresController.cs` y `src/Tutorias.Web/Views/Citas/Solicitar.cshtml`

## Fase 8: HU-06 Solicitar cita (P1)

**Prueba independiente**: una reserva valida produce folio `Solicitada`; dos solicitudes simultaneas no duplican cita.

- [ ] T029 [P] [US6] Crear pruebas de anticipacion, folio, conflicto y concurrencia en `tests/Tutorias.IntegrationTests/Citas/SolicitarCitaTests.cs`
- [X] T030 [US6] Implementar secuencia anual, transaccion y caso de uso de solicitud en `src/Tutorias.Application/Features/Citas/SolicitarCita/` y `src/Tutorias.Infrastructure/Persistence/`
- [ ] T031 [US6] Crear API y flujo Razor de cinco pasos de cita en `src/Tutorias.Web/Api/V1/CitasController.cs` y `src/Tutorias.Web/Views/Citas/`

## Fase 9: HU-07 Confirmar cita (P1)

**Prueba independiente**: solo el tutor asignado confirma una cita solicitada o reprogramada.

- [ ] T032 [P] [US7] Crear pruebas de transicion y propiedad al confirmar en `tests/Tutorias.Domain.Tests/Citas/ConfirmarCitaTests.cs`
- [X] T033 [US7] Implementar confirmacion y auditoria en `src/Tutorias.Application/Features/Citas/ConfirmarCita/`
- [X] T034 [US7] Agregar accion de confirmacion a API y agenda en `src/Tutorias.Web/Api/V1/CitasController.cs` y `src/Tutorias.Web/Views/Agenda/Index.cshtml`

## Fase 10: HU-08 Cancelar cita (P1)

**Prueba independiente**: estudiante cancela solo dentro de plazo y tutor cancela con motivo.

- [ ] T035 [P] [US8] Crear pruebas de plazo, estados terminales y auditoria en `tests/Tutorias.Domain.Tests/Citas/CancelarCitaTests.cs`
- [X] T036 [US8] Implementar cancelacion por estudiante o tutor en `src/Tutorias.Application/Features/Citas/CancelarCita/`
- [X] T037 [US8] Agregar cancelacion confirmada en API y vistas en `src/Tutorias.Web/Api/V1/CitasController.cs` y `src/Tutorias.Web/Views/Citas/`

## Fase 11: HU-09 Reprogramar cita (P2)

**Prueba independiente**: una reprogramacion valida cambia estado sin conflictos.

- [ ] T038 [P] [US9] Crear pruebas de transaccion y conflicto al reprogramar en `tests/Tutorias.IntegrationTests/Citas/ReprogramarCitaTests.cs`
- [ ] T039 [US9] Implementar reprogramacion en `src/Tutorias.Application/Features/Citas/ReprogramarCita/`
- [ ] T040 [US9] Agregar API y formulario de reprogramacion en `src/Tutorias.Web/Api/V1/CitasController.cs` y `src/Tutorias.Web/Views/Citas/`

## Fase 12: HU-10 Registrar asistencia e inasistencia (P1)

**Prueba independiente**: solo una cita confirmada admite asistencia o inasistencia.

- [ ] T041 [P] [US10] Crear pruebas de estados y auditoria en `tests/Tutorias.Domain.Tests/Citas/RegistrarAsistenciaTests.cs`
- [X] T042 [US10] Implementar asistencia e inasistencia en `src/Tutorias.Application/Features/Citas/RegistrarAsistencia/`
- [X] T043 [US10] Agregar acciones de agenda y API en `src/Tutorias.Web/Api/V1/CitasController.cs` y `src/Tutorias.Web/Views/Agenda/Index.cshtml`

## Fase 13: HU-11 Registrar tutoria (P1)

**Prueba independiente**: la cita confirmada admite una sola tutoria con campos obligatorios.

- [ ] T044 [P] [US11] Crear pruebas de registro unico y transicion en `tests/Tutorias.IntegrationTests/Tutorias/RegistrarTutoriaTests.cs`
- [X] T045 [US11] Implementar tutoria y validaciones en `src/Tutorias.Application/Features/Tutorias/RegistrarTutoria/`
- [X] T046 [US11] Crear API y formulario en `src/Tutorias.Web/Api/V1/TutoriasController.cs` y `src/Tutorias.Web/Views/Tutorias/`

## Fase 14: HU-12 Crear acuerdos (P1)

**Prueba independiente**: una tutoria permite varios acuerdos con fecha valida.

- [ ] T047 [P] [US12] Crear pruebas de fecha y estado inicial en `tests/Tutorias.Domain.Tests/Acuerdos/CrearAcuerdoTests.cs`
- [X] T048 [US12] Implementar creacion de acuerdos en `src/Tutorias.Application/Features/Acuerdos/CrearAcuerdo/`
- [X] T049 [US12] Crear API y formulario en `src/Tutorias.Web/Api/V1/AcuerdosController.cs` y `src/Tutorias.Web/Views/Acuerdos/`

## Fase 15: HU-13 Actualizar acuerdos (P1)

**Prueba independiente**: se registra cumplimiento y los acuerdos vencidos se muestran correctamente.

- [ ] T050 [P] [US13] Crear pruebas de estados, vencimiento e historial en `tests/Tutorias.Domain.Tests/Acuerdos/ActualizarAcuerdoTests.cs`
- [X] T051 [US13] Implementar actualizacion de acuerdos en `src/Tutorias.Application/Features/Acuerdos/ActualizarAcuerdo/`
- [ ] T052 [US13] Agregar actualizacion y lista en `src/Tutorias.Web/Api/V1/AcuerdosController.cs` y `src/Tutorias.Web/Views/Acuerdos/`

## Fase 16: HU-14 Justificar inasistencia (P2)

**Prueba independiente**: estudiante justifica una inasistencia dentro de plazo con archivo valido.

- [ ] T053 [P] [US14] Crear pruebas de plazo, unicidad y archivos en `tests/Tutorias.IntegrationTests/Justificaciones/RegistrarJustificacionTests.cs`
- [ ] T054 [US14] Implementar validacion y almacenamiento seguro en `src/Tutorias.Application/Features/Justificaciones/RegistrarJustificacion/` y `src/Tutorias.Infrastructure/Files/`
- [ ] T055 [US14] Crear API y formulario en `src/Tutorias.Web/Api/V1/JustificacionesController.cs` y `src/Tutorias.Web/Views/Justificaciones/`

## Fase 17: HU-15 Revisar justificacion (P2)

**Prueba independiente**: tutor o coordinador asignado resuelve una justificacion una sola vez.

- [ ] T056 [P] [US15] Crear pruebas de permiso y resolucion unica en `tests/Tutorias.IntegrationTests/Justificaciones/RevisarJustificacionTests.cs`
- [ ] T057 [US15] Implementar aprobacion y rechazo por recurso en `src/Tutorias.Application/Features/Justificaciones/RevisarJustificacion/`
- [ ] T058 [US15] Agregar revision y descarga autorizada en `src/Tutorias.Web/Api/V1/JustificacionesController.cs` y `src/Tutorias.Web/Views/Justificaciones/`

## Fase 18: HU-16 Consultar historial (P1)

**Prueba independiente**: estudiante filtra su historial y no consulta datos ajenos.

- [ ] T059 [P] [US16] Crear pruebas de propiedad y filtros en `tests/Tutorias.IntegrationTests/Historial/HistorialTests.cs`
- [X] T060 [US16] Implementar historial paginado en `src/Tutorias.Application/Features/Historial/`
- [X] T061 [US16] Crear API y linea de tiempo en `src/Tutorias.Web/Api/V1/HistorialController.cs` y `src/Tutorias.Web/Views/Historial/`

## Fase 19: HU-17 Consultar agenda (P1)

**Prueba independiente**: tutor ve solo su agenda filtrada con citas proximas.

- [ ] T062 [P] [US17] Crear pruebas de propiedad y filtros en `tests/Tutorias.IntegrationTests/Agenda/AgendaTests.cs`
- [X] T063 [US17] Implementar consulta de agenda en `src/Tutorias.Application/Features/Citas/ConsultarAgenda/`
- [X] T064 [US17] Crear panel de tutor y agenda en `src/Tutorias.Web/Controllers/HomeController.cs`, `src/Tutorias.Web/Views/Home/PanelTutor.cshtml` y `src/Tutorias.Web/Views/Agenda/`

## Fase 20: HU-18 Consultar indicadores (P1)

**Prueba independiente**: coordinador ve indicadores del periodo y solo programas asignados.

- [ ] T065 [P] [US18] Crear pruebas de agregacion y autorizacion por programa en `tests/Tutorias.IntegrationTests/Indicadores/IndicadoresTests.cs`
- [X] T066 [US18] Implementar consulta agregada en `src/Tutorias.Application/Features/Indicadores/`
- [X] T067 [US18] Crear API y panel en `src/Tutorias.Web/Api/V1/IndicadoresController.cs` y `src/Tutorias.Web/Views/Indicadores/`

## Fase 21: HU-19 Generar reportes (P2)

**Prueba independiente**: reporte filtra programa autorizado y coincide con indicadores.

- [ ] T068 [P] [US19] Crear pruebas de filtros y autorizacion en `tests/Tutorias.IntegrationTests/Reportes/ReportesTests.cs`
- [ ] T069 [US19] Implementar reporte paginado en `src/Tutorias.Application/Features/Reportes/GenerarReporte/`
- [ ] T070 [US19] Crear API y vista en `src/Tutorias.Web/Api/V1/ReportesController.cs` y `src/Tutorias.Web/Views/Reportes/`

## Fase 22: HU-20 Exportar reportes (P2)

**Prueba independiente**: exportacion CSV conserva filtros, encabezados y espanol.

- [ ] T071 [P] [US20] Crear pruebas de CSV filtrado y vacio en `tests/Tutorias.IntegrationTests/Reportes/ExportacionCsvTests.cs`
- [ ] T072 [US20] Implementar CSV UTF-8 BOM progresivo en `src/Tutorias.Infrastructure/Reporting/CsvReportWriter.cs`
- [ ] T073 [US20] Agregar exportacion en `src/Tutorias.Web/Api/V1/ReportesController.cs`

## Fase 23: HU-21 Administrar catalogos (P2)

**Prueba independiente**: administrador gestiona programas y periodos sin duplicados ni superposicion.

- [ ] T074 [P] [US21] Crear pruebas de catalogos y periodos en `tests/Tutorias.Application.Tests/Catalogos/CatalogosTests.cs`
- [ ] T075 [US21] Implementar programas y periodos en `src/Tutorias.Application/Features/ProgramasAcademicos/` y `src/Tutorias.Application/Features/PeriodosAcademicos/`
- [ ] T076 [US21] Crear API y vistas en `src/Tutorias.Web/Api/V1/ProgramasController.cs`, `src/Tutorias.Web/Api/V1/PeriodosController.cs` y `src/Tutorias.Web/Views/Catalogos/`

## Fase 24: HU-22 Administrar usuarios (P1)

**Prueba independiente**: administrador desactiva y reactiva sin perder su propio acceso.

- [ ] T077 [P] [US22] Crear pruebas de activacion y autoproteccion en `tests/Tutorias.IntegrationTests/Usuarios/AdministrarUsuariosTests.cs`
- [X] T078 [US22] Implementar usuarios y roles en `src/Tutorias.Application/Features/Auth/AdministrarUsuarios/`
- [X] T079 [US22] Crear API y vistas en `src/Tutorias.Web/Api/V1/UsuariosController.cs`, `src/Tutorias.Web/Controllers/UsuariosController.cs` y `src/Tutorias.Web/Views/Usuarios/`

## Fase 25: Cierre Transversal

- [ ] T080 [P] Validar accesibilidad y adaptacion 360 px en `src/Tutorias.Web/Views/` y `src/Tutorias.Web/wwwroot/`
- [ ] T081 [P] Completar pruebas de autorizacion, acceso al panel administrativo, cierre de sesion, mensajes de error de formularios, Problem Details y trazabilidad en `tests/Tutorias.IntegrationTests/`
- [ ] T082 [P] Agregar pruebas de rendimiento, incluido ordenamiento de DateTimeOffset para historial y agenda, en `tests/Tutorias.IntegrationTests/Performance/`
- [X] T083 Definir respaldo y restauracion en `docs/backup-and-restore.md`
- [ ] T084 Actualizar Swagger, README y decisiones en `docs/`, `README.md` y `specs/001-gestion-tutorias/contracts/openapi.yaml`
- [ ] T085 Ejecutar `specs/001-gestion-tutorias/quickstart.md` y registrar resultados en `docs/test-evidence/quickstart.md`

## Dependencias y Orden de Ejecucion

- Fase 1 precede a Fase 2; Fase 2 bloquea todas las historias.
- US6 depende de US2, US3, US4 y US5; US7 a US10 dependen de US6; US11 depende de US7; US12 y US13 dependen de US11; US14 y US15 dependen de US10; US20 depende de US19.
- US18 y US19 requieren datos de citas y asignaciones de coordinacion; US21 debe existir antes de operar estudiantes, tutores o citas reales.
- Tras Fase 2, US2, US3, US4, US21 y US22 pueden comenzar en paralelo. Las tareas con `[P]` no comparten archivos con sus dependencias.

## Estrategia de Implementacion

1. Completar Fases 1 y 2.
2. Entregar US1 a US6 y validar la reserva sin conflictos como primer incremento funcional.
3. Entregar US7 a US13, US16 y US17 para completar la atencion y seguimiento.
4. Entregar US14, US15 y US18 a US22; finalizar con Fase 25 y la guia `quickstart.md`.
