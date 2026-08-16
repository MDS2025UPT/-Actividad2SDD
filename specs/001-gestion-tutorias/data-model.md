# Modelo de Datos

## Convenciones

- Entidades principales usan `Guid` generado por la aplicacion.
- Instantes usan `DateTimeOffset` UTC; fechas academicas usan `DateOnly`; horarios recurrentes usan
  `TimeOnly`.
- Enumeraciones se persisten como enteros y se presentan con nombres comprensibles.
- Usuarios, estudiantes, tutores, programas, periodos y disponibilidades usan `Activo`; citas,
  tutorias, acuerdos, justificaciones y auditorias no se eliminan fisicamente.

## Entidades

| Entidad | Campos principales | Relaciones y reglas |
| --- | --- | --- |
| ApplicationUser | Id, nombre, apellidos, correo, activo, fechaRegistroUtc | Identidad y credenciales; correo unico; tiene un rol principal. |
| Estudiante | Id, usuarioId, matricula, programaId, semestre, activo | Uno a uno con usuario; matricula y usuario unicos; semestre 1 a 15. |
| Tutor | Id, usuarioId, numeroEmpleado, programaId, especialidad, activo | Uno a uno con usuario; numero y usuario unicos. |
| ProgramaAcademico | Id, nombre, clave, activo | Nombre y clave unicos; agrupa estudiantes y tutores. |
| PeriodoAcademico | Id, nombre, cuatrimestre, anio, fechaInicio, fechaFin, esActual, activo | Inicio anterior a fin; nombre unico; no hay periodos actuales superpuestos. |
| AsignacionCoordinacion | coordinadorId, programaId | Determina los programas autorizados para el coordinador. |
| Disponibilidad | Id, tutorId, diaSemana, horaInicio, horaFin, activa | Inicio anterior a fin; no hay bloques activos superpuestos por tutor. |
| Cita | Id, folio, estudianteId, tutorId, periodoId, inicioUtc, finUtc, motivo, modalidad, ubicacion, enlaceVirtual, estado | Folio unico; inicio anterior a fin; evita intervalos activos superpuestos. |
| Tutoria | Id, citaId, tema, descripcion, resultado, observaciones, registradaPor, fechaRegistroUtc | Una por cita; solo desde cita confirmada. |
| Acuerdo | Id, tutoriaId, descripcion, responsableUsuarioId, fechaCompromiso, estado, fechaCumplimientoUtc | Compromiso no anterior a tutoria; cumplimiento requiere fecha. |
| Justificacion | Id, citaId, motivo, evidenciaRuta, nombreOriginal, tipoContenido, estado, comentarioRevision, revisadaPor, fechas | Una por cita; rechazo requiere comentario; resuelta no cambia. |
| Auditoria | Id, usuarioId, accion, entidad, entidadId, resultado, traceId, fechaUtc, datosAdicionales | Historico sin secretos ni contenido de archivos. |
| SecuenciaFolioAnual | anio, ultimoValor | Produce el siguiente folio dentro de la transaccion de cita. |

## Indices y Restricciones

- Unicos: correo normalizado, matricula, numero de empleado, clave y nombre de programa, nombre de
  periodo, folio, usuarioId de estudiante y tutor, citaId de tutoria y justificacion.
- Busqueda: `TutorId + FechaHoraInicioUtc`, `EstudianteId + FechaHoraInicioUtc`, `PeriodoAcademicoId`,
  estado de cita y fecha compromiso de acuerdo.
- Los filtros de registros activos se expresan por consulta cuando eso haga visible la regla.

## Estados y Transiciones

`Cita`: `Solicitada -> Confirmada | Reprogramada | Cancelada`; `Reprogramada -> Confirmada |
Cancelada`; `Confirmada -> Realizada | Inasistencia | Reprogramada | Cancelada`. Los tres ultimos
estados terminales son `Realizada`, `Inasistencia` y `Cancelada`.

`Acuerdo`: `Pendiente`, `EnProceso`, `Cumplido`, `Vencido`. Un pendiente o en proceso vencido se
presenta como `Vencido`; al cumplir se registra fecha.

`Justificacion`: `Pendiente`, `Aprobada`, `Rechazada`; solo la pendiente se resuelve una vez.

## Reglas Criticas de Consistencia

- Citas nuevas inician `Solicitada`, respetan disponibilidad activa y tienen al menos 24 horas.
- Estudiante y tutor no tienen dos citas activas superpuestas.
- El estudiante solo cancela hasta 12 horas antes; el tutor cancela citas futuras con motivo.
- Solo una cita confirmada puede convertirse en realizada o inasistencia.
- La justificacion se recibe como maximo tres dias habiles despues de la inasistencia.
