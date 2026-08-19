# Especificacion Funcional: Gestion Integral de Tutorias Universitarias

**Feature Branch**: `001-gestion-tutorias`

**Created**: 2026-08-15

**Status**: Borrador

**Input**: Sistema centralizado para administrar estudiantes, tutores, disponibilidad, citas,
tutorias, acuerdos, justificaciones, indicadores, reportes y auditoria.

## Objetivo y Alcance

La universidad requiere sustituir hojas de calculo, documentos independientes y comunicacion
informal por un sistema web centralizado de tutorias. El sistema permitira que estudiantes y
tutores realicen sus actividades principales sin intervencion administrativa, y que coordinadores
dispongan de informacion e indicadores actualizados para seguimiento y toma de decisiones.

El alcance incluye autenticacion, control de acceso, administracion de personas y catalogos,
disponibilidad, citas, sesiones, acuerdos, justificaciones, historiales, agenda, indicadores,
reportes CSV y bitacora. No incluye aplicacion movil nativa, funcionamiento sin conexion,
videollamadas, firma electronica, pagos, integraciones con calendarios o sistemas escolares,
mensajeria SMS o WhatsApp, inteligencia artificial, ni diagnosticos psicologicos o medicos.

## Historias de Usuario y Pruebas

### HU-01 - Iniciar sesion (Prioridad: P1)

Como usuario registrado, quiero iniciar sesion con mi correo institucional y contrasena para acceder
solo a las funciones de mi rol.

**Requisitos relacionados**: RF-01, RF-02, RF-28, RF-29, RN-01, RN-20.

**Prueba independiente**: acceder con credenciales validas, invalidas y de un usuario inactivo.

**Criterios de aceptacion**:

1. Un usuario activo con credenciales validas accede al panel de su rol.
2. El administrador accede a una pagina de inicio con enlaces directos a todas las funciones que
   tiene autorizadas.
3. El panel administrativo requiere una sesion autenticada con rol `Administrador`; un usuario no
   autenticado es dirigido al inicio de sesion y otro rol no puede acceder.
4. Credenciales incorrectas no dan acceso y muestran un mensaje que no identifica la credencial
   erronea.
5. Un usuario inactivo no puede iniciar sesion.
6. El usuario puede cerrar sesion y cambiar su contrasena.
7. Todo usuario autenticado dispone de un boton visible para cerrar sesion.
8. La barra de navegacion muestra el nombre de la cuenta autenticada y su rol como Administrador,
   Profesor, Alumno o Coordinador, integrado al diseno visual sin colores de alerta.

### HU-02 - Registrar estudiante (Prioridad: P1)

Como administrador, quiero registrar estudiantes con informacion academica para incorporarlos al
proceso institucional de tutorias.

**Requisitos relacionados**: RF-03, RF-26, RN-01, RN-02, RN-19, RN-23.

**Prueba independiente**: registrar un estudiante valido y probar matricula, correo, campos
obligatorios invalidos y confirmacion de contrasena distinta.

**Criterios de aceptacion**:

1. Matricula y correo institucional son unicos y los campos requeridos se validan.
2. El estudiante queda activo inicialmente y recibe una confirmacion visible del registro.
3. Los datos invalidos conservan la captura y muestran mensajes comprensibles.
4. El formulario solicita confirmar la contrasena y no crea la cuenta si ambas capturas no coinciden.

### HU-03 - Registrar tutor (Prioridad: P1)

Como administrador, quiero registrar tutores vinculados a un programa academico para que puedan
proporcionar tutorias.

**Requisitos relacionados**: RF-04, RF-05, RF-26, RN-01, RN-03, RN-19, RN-23.

**Prueba independiente**: registrar un tutor valido y probar correo, numero de empleado, programa y
confirmacion de contrasena invalidos o duplicados.

**Criterios de aceptacion**:

1. Numero de empleado y correo institucional son unicos.
2. El tutor queda asociado a un programa academico y activo inicialmente.
3. El sistema confirma el registro y comunica los errores de captura con claridad.
4. El formulario solicita confirmar la contrasena y no crea la cuenta si ambas capturas no coinciden.

### HU-04 - Configurar disponibilidad (Prioridad: P1)

Como tutor, quiero definir los dias y horarios en que puedo atender para que los estudiantes solo
seleccionen espacios disponibles.

**Requisitos relacionados**: RF-07, RF-14, RN-05, RN-06.

**Prueba independiente**: crear, desactivar y consultar bloques de disponibilidad, incluidos
horarios superpuestos.

**Criterios de aceptacion**:

1. La hora de inicio es anterior a la hora de fin y no se permiten bloques superpuestos.
2. El tutor puede activar o desactivar bloques futuros.
3. Cambiar disponibilidad no modifica citas ya confirmadas.
4. Los estudiantes solo pueden ver bloques activos.

### HU-05 - Consultar horarios disponibles (Prioridad: P1)

Como estudiante, quiero consultar los horarios disponibles de un tutor para seleccionar un espacio
adecuado.

**Requisitos relacionados**: RF-08, RF-14, RN-05, RN-06, RN-07.

**Prueba independiente**: seleccionar tutor y fecha con espacios disponibles, reservados, inactivos
y sin disponibilidad.

**Criterios de aceptacion**:

1. La consulta permite seleccionar tutor y fecha.
2. Solo muestra horarios futuros, activos y no reservados.
3. Cuando no hay horarios, muestra un mensaje claro y no una agenda vacia sin explicacion.
4. Los horarios se muestran en la zona horaria institucional, sin que la zona local del navegador
   modifique la hora configurada por el tutor.
5. La seleccion de fecha solo ofrece dias futuros que coinciden con la disponibilidad activa del
   tutor elegido.

### HU-06 - Solicitar cita (Prioridad: P1)

Como estudiante, quiero solicitar una cita con un tutor para recibir orientacion academica.

**Requisitos relacionados**: RF-09, RF-10, RF-14, RF-29, RN-04 a RN-08.

**Prueba independiente**: reservar un horario disponible y verificar conflictos de tutor, estudiante
y solicitud simultanea.

**Criterios de aceptacion**:

1. El estudiante selecciona tutor, fecha, horario, modalidad y motivo en no mas de cinco
   interacciones principales.
2. Al confirmar, el horario sigue disponible, pertenece a disponibilidad activa y esta al menos a
   24 horas de distancia.
3. El sistema genera identificador y folio unicos, inicia la cita como `Solicitada` y muestra un
   resumen visible.
4. No se crean citas duplicadas por solicitudes simultaneas ni citas activas superpuestas para el
   tutor o estudiante.
5. La cita dura 30 minutos y se asigna automaticamente a un periodo activo que contiene su fecha.
   Si no existe, el sistema crea el cuatrimestre correspondiente; si existe pero esta inactivo, lo
   reactiva. Solo se puede solicitar con un horario mostrado como disponible.

### HU-07 - Confirmar cita (Prioridad: P1)

Como tutor, quiero confirmar una cita solicitada para informar al estudiante que sera atendido.

**Requisitos relacionados**: RF-11, RF-14, RN-04, RN-10.

**Prueba independiente**: confirmar una cita propia solicitada o reprogramada e intentar confirmar
una cita ajena o en un estado no permitido.

**Criterios de aceptacion**:

1. Solo el tutor asignado puede confirmar una cita `Solicitada` o `Reprogramada`.
2. La cita cambia a `Confirmada`, la agenda lo refleja y el estudiante puede consultar el nuevo
   estado.

### HU-08 - Cancelar cita (Prioridad: P1)

Como estudiante o tutor, quiero cancelar una cita para liberar el horario cuando la atencion no sea
posible.

**Requisitos relacionados**: RF-12, RF-14, RN-09, RN-10.

**Prueba independiente**: cancelar como estudiante dentro y fuera del plazo, y como tutor con motivo.

**Criterios de aceptacion**:

1. El estudiante puede cancelar hasta 12 horas antes de la cita.
2. El tutor puede cancelar una cita futura proporcionando un motivo.
3. Las citas `Realizada` y `Cancelada` no pueden cancelarse de nuevo.
4. El horario se libera cuando corresponde y se registra quien realizo la cancelacion.

### HU-09 - Reprogramar cita (Prioridad: P2)

Como tutor, quiero proponer una nueva fecha y horario para conservar la atencion cuando la cita
original no pueda realizarse.

**Requisitos relacionados**: RF-13, RF-14, RN-05 a RN-08, RN-10.

**Prueba independiente**: reprogramar a un espacio valido y probar conflictos, espacios inactivos y
estados no permitidos.

**Criterios de aceptacion**:

1. La nueva fecha pertenece a disponibilidad activa y no genera conflictos para tutor o estudiante.
2. La cita cambia a `Reprogramada` y el estudiante puede consultar la nueva fecha.
3. Una cita reprogramada debe confirmarse antes de marcarse como realizada o inasistencia.

### HU-10 - Registrar asistencia o inasistencia (Prioridad: P1)

Como tutor, quiero registrar asistencia o inasistencia para mantener actualizado el resultado de la
cita.

**Requisitos relacionados**: RF-15, RF-27, RN-10.

**Prueba independiente**: registrar ambos resultados para una cita confirmada e intentar hacerlo en
una cita de otro estado.

**Criterios de aceptacion**:

1. Solo se registran resultados para citas `Confirmada` y solo el tutor asignado puede hacerlo.
2. Al registrar inasistencia, la cita cambia a `Inasistencia`.
3. La operacion guarda fecha, hora y usuario responsable.

### HU-11 - Registrar tutoria (Prioridad: P1)

Como tutor, quiero documentar la sesion realizada para conservar evidencia de los temas y resultados.

**Requisitos relacionados**: RF-16, RF-21, RF-27, RN-10 a RN-12, RN-19.

**Prueba independiente**: guardar una tutoria valida en una cita confirmada y probar campos
requeridos, citas no confirmadas y un segundo registro.

**Criterios de aceptacion**:

1. La cita debe estar `Confirmada`; tema, descripcion y resultado son obligatorios, y observaciones
   son opcionales.
2. Cada cita admite un solo registro de tutoria.
3. Al guardar, la cita cambia a `Realizada`; el estudiante puede consultarla conforme a sus permisos.
4. El registro historico no se elimina fisicamente.

### HU-12 - Crear acuerdos (Prioridad: P1)

Como tutor, quiero registrar compromisos derivados de una tutoria para dar seguimiento a las acciones
acordadas.

**Requisitos relacionados**: RF-17, RF-21, RN-13, RN-14, RN-19.

**Prueba independiente**: crear varios acuerdos para una tutoria y probar fecha anterior o datos
requeridos ausentes.

**Criterios de aceptacion**:

1. Cada acuerdo pertenece a una tutoria e incluye descripcion, responsable y fecha compromiso.
2. La fecha compromiso no es anterior a la fecha de la tutoria.
3. El acuerdo inicia como `Pendiente` y una tutoria puede tener varios acuerdos.

### HU-13 - Actualizar acuerdos (Prioridad: P1)

Como tutor, quiero actualizar el estado de un acuerdo para documentar su avance y cumplimiento.

**Requisitos relacionados**: RF-18, RF-21, RF-27, RN-13 a RN-15, RN-19.

**Prueba independiente**: actualizar un acuerdo a cada estado permitido y comprobar vencimiento y
fecha de cumplimiento.

**Criterios de aceptacion**:

1. Los estados permitidos son `Pendiente`, `En proceso`, `Cumplido` y `Vencido`.
2. Al marcar un acuerdo como `Cumplido`, se registra la fecha de cumplimiento.
3. Un acuerdo no concluido despues de su fecha compromiso se muestra como `Vencido`.
4. Se conserva el historial para auditoria y el estudiante consulta los acuerdos donde es responsable.

### HU-14 - Justificar inasistencia (Prioridad: P2)

Como estudiante, quiero registrar una justificacion para solicitar la revision de mi ausencia.

**Requisitos relacionados**: RF-19, RF-21, RF-27, RN-16 a RN-19.

**Prueba independiente**: registrar una justificacion valida y probar plazo, duplicidad, tipo y tamano
de evidencia.

**Criterios de aceptacion**:

1. Solo se justifica una cita `Inasistencia` dentro de los tres dias habiles posteriores.
2. El motivo es obligatorio y la evidencia opcional solo admite PDF, JPG o PNG de hasta 5 MB.
3. Cada cita admite una justificacion, que inicia como `Pendiente de revision`.

### HU-15 - Revisar justificacion (Prioridad: P2)

Como tutor o coordinador, quiero aprobar o rechazar una justificacion para mantener actualizado el
resultado de la inasistencia.

**Requisitos relacionados**: RF-20, RF-21, RF-27, RN-18.

**Prueba independiente**: resolver una justificacion pendiente como aprobada y rechazada, e intentar
resolverla una segunda vez.

**Criterios de aceptacion**:

1. Solo se revisan justificaciones `Pendiente de revision`.
2. El revisor puede aprobar o rechazar; el rechazo requiere comentario.
3. La justificacion se resuelve una sola vez, registra revisor y fecha, y el estudiante consulta el
   resultado.

### HU-16 - Consultar historial (Prioridad: P1)

Como estudiante, quiero consultar mis citas, tutorias y acuerdos para conocer mi seguimiento
academico.

**Requisitos relacionados**: RF-21, RN-19, RN-22.

**Prueba independiente**: consultar historial propio con filtros y tratar de consultar datos de otro
estudiante.

**Criterios de aceptacion**:

1. El estudiante solo consulta su propia informacion.
2. Puede filtrar por periodo academico y estado.
3. El historial muestra fechas, tutores, estados, citas, tutorias y acuerdos.
4. Si no hay registros, se muestra un estado vacio comprensible.

### HU-17 - Consultar agenda (Prioridad: P1)

Como tutor, quiero consultar mis citas para organizar las tutorias que debo atender.

**Requisitos relacionados**: RF-22, RF-30, RN-22.

**Prueba independiente**: consultar agenda propia con filtros y verificar los cambios de estado.

**Criterios de aceptacion**:

1. La agenda muestra solo citas asignadas al tutor y permite filtrar por fecha y estado.
2. Cada cita muestra estudiante, horario, modalidad y estado en texto.
3. Las citas proximas se distinguen claramente y los cambios aparecen al actualizar la agenda.
4. Al iniciar sesion, el tutor accede a un panel con enlaces directos a su agenda y disponibilidad.

### HU-18 - Consultar indicadores (Prioridad: P1)

Como coordinador, quiero consultar indicadores de los programas que administro para evaluar la
atencion academica.

**Requisitos relacionados**: RF-23, RN-21, RN-22.

**Prueba independiente**: seleccionar periodo y filtros, y comparar los valores con el conjunto de
citas y acuerdos correspondiente.

**Criterios de aceptacion**:

1. El coordinador selecciona un periodo y puede filtrar por los programas asignados y sus tutores.
2. Se muestran citas solicitadas, realizadas, canceladas, inasistencias, justificaciones aprobadas y
   rechazadas, y acuerdos pendientes y vencidos.
3. Un periodo sin informacion muestra ceros; los datos corresponden exclusivamente al periodo
   seleccionado.
4. El administrador consulta todos los programas y, si no selecciona un periodo, el sistema muestra
   los indicadores del periodo academico actual.
5. El panel incluye una grafica de barras con la cantidad de solicitudes registradas por cada mes del
   periodo consultado, incluidos los meses sin solicitudes.

### HU-19 - Generar reportes (Prioridad: P2)

Como coordinador, quiero generar reportes de los programas que administro para analizar y presentar
los resultados de las tutorias.

**Requisitos relacionados**: RF-24, RN-21, RN-22.

**Prueba independiente**: generar reporte con cada filtro, combinacion de filtros y sin resultados.

**Criterios de aceptacion**:

1. Se puede filtrar por periodo, programa academico asignado, tutor, estudiante y estado.
2. Los filtros aplicados se muestran en el resultado.
3. El reporte es consistente con los indicadores y muestra un estado vacio cuando no hay resultados.

### HU-20 - Exportar reportes (Prioridad: P2)

Como coordinador, quiero exportar los resultados de un reporte para utilizarlos en actividades
institucionales.

**Requisitos relacionados**: RF-25.

**Prueba independiente**: exportar un reporte filtrado y otro sin resultados.

**Criterios de aceptacion**:

1. La exportacion genera un archivo CSV con los filtros aplicados y encabezados comprensibles.
2. El archivo conserva correctamente textos en espanol y su nombre identifica tipo de reporte y fecha.
3. Cuando no hay resultados, el archivo contiene solo encabezados.

### HU-21 - Administrar catalogos (Prioridad: P2)

Como administrador, quiero administrar programas y periodos academicos para mantener actualizada la
configuracion institucional.

**Requisitos relacionados**: RF-05, RF-06, RN-19.

**Prueba independiente**: crear, actualizar y desactivar catalogos, y probar duplicados y periodos
con fechas invalidas o superpuestas.

**Criterios de aceptacion**:

1. No se permiten nombres duplicados dentro de un catalogo.
2. Los registros usados historicamente no se eliminan fisicamente.
3. Un periodo tiene fecha de inicio anterior a su fecha final.
4. Solo un periodo puede estar marcado como actual cuando sus fechas se superponen.

### HU-22 - Administrar usuarios (Prioridad: P1)

Como administrador, quiero activar o desactivar usuarios para controlar el acceso al sistema.

**Requisitos relacionados**: RF-26, RF-27, RN-20.

**Prueba independiente**: desactivar, reactivar e intentar desactivar la propia cuenta administrativa.

**Criterios de aceptacion**:

1. Un usuario desactivado no inicia sesion ni crea operaciones; su informacion historica permanece.
2. Un usuario puede reactivarse y se registra quien realizo el cambio.
3. El administrador no puede eliminar accidentalmente su propio acceso.

### Casos Limite y Errores

| ID | Situacion | Comportamiento esperado | Mensaje para el usuario |
| --- | --- | --- | --- |
| CE-01 | Correo, matricula o empleado duplicado | No se guarda el registro duplicado. | "Este dato ya esta registrado. Verifica la informacion." |
| CE-02 | Usuario inexistente o inactivo | Se bloquea el acceso o la operacion. | "No fue posible completar la operacion con esta cuenta." |
| CE-03 | Credenciales incorrectas | No se inicia sesion ni se revela cual dato fallo. | "Correo o contrasena incorrectos." |
| CE-04 | Usuario sin permisos | Se niega el acceso sin revelar datos protegidos. | "No tienes permiso para realizar esta accion." |
| CE-05 | Horario reservado por otra solicitud | No se crea una segunda cita y se vuelve a mostrar disponibilidad. | "Este horario acaba de ser reservado. Elige otro horario." |
| CE-06 | Cita fuera de disponibilidad | No se crea ni reprograma la cita. | "El horario seleccionado ya no esta disponible." |
| CE-07 | Solicitud con menos de 24 horas | No se crea la cita. | "Selecciona un horario con al menos 24 horas de anticipacion." |
| CE-08 | Cancelacion fuera de plazo | No se cancela por el estudiante. | "Esta cita ya no puede cancelarse desde tu cuenta." |
| CE-09 | Tutor o estudiante desactivado | Se impide crear o continuar operaciones nuevas. | "No se puede continuar porque una cuenta relacionada esta inactiva." |
| CE-10 | Tutoria para cita no confirmada | No se permite guardar la tutoria. | "Solo puedes registrar una tutoria para una cita confirmada." |
| CE-11 | Segunda tutoria de la misma cita | Se conserva el registro existente y se rechaza el duplicado. | "Esta cita ya tiene una tutoria registrada." |
| CE-12 | Justificacion fuera de plazo | No se permite registrar la justificacion. | "El plazo para justificar esta inasistencia ya vencio." |
| CE-13 | Archivo no permitido | El archivo no se adjunta. | "Adjunta un archivo PDF, JPG o PNG." |
| CE-14 | Archivo mayor de 5 MB | El archivo no se adjunta y se conserva el resto del formulario. | "El archivo debe pesar 5 MB o menos." |
| CE-15 | Transicion de estado invalida | El estado no cambia y se conserva el historial. | "Esta accion no esta disponible para el estado actual de la cita." |
| CE-16 | Fecha compromiso anterior a tutoria | No se guarda el acuerdo. | "La fecha compromiso debe ser igual o posterior a la tutoria." |
| CE-17 | Periodo sin informacion | Se muestran valores en cero o estado vacio segun la consulta. | "No hay informacion para el periodo seleccionado." |
| CE-18 | Solicitudes simultaneas | Solo una reserva confirma el horario; las demas reciben disponibilidad actualizada. | "Este horario acaba de ser reservado. Elige otro horario." |
| CE-19 | Reporte sin resultados | Se muestra estado vacio y la exportacion conserva encabezados. | "No hay resultados con los filtros seleccionados." |
| CE-20 | Perdida de conexion | No se confirma una operacion cuyo resultado no pueda verificarse; se conserva la captura. | "Se perdio la conexion. Verifica el resultado antes de intentarlo de nuevo." |
| CE-21 | Consulta de informacion ajena | Se niega acceso y no se muestran datos. | "No tienes permiso para consultar esta informacion." |
| CE-22 | Sesion expirada durante formulario | Se solicita iniciar sesion y se conserva la captura cuando sea posible. | "Tu sesion termino. Inicia sesion para continuar." |
| CE-23 | Confirmacion de contrasena distinta | No se crea la cuenta y se conserva la captura no sensible. | "La confirmacion de contrasena no coincide." |

## Requisitos

### Requisitos Funcionales

- **RF-01**: El sistema debe autenticar por correo institucional y contrasena, permitir cierre de
  sesion y cambio de contrasena.
- **RF-02**: El sistema debe autorizar cada operacion segun el rol y proteger la informacion ajena.
- **RF-03**: El administrador debe registrar, consultar, actualizar, activar y desactivar estudiantes.
- **RF-04**: El administrador debe registrar, consultar, actualizar, activar y desactivar tutores.
- **RF-05**: El administrador debe gestionar programas academicos sin eliminar historiales.
- **RF-06**: El administrador debe gestionar periodos academicos sin eliminar historiales.
- **RF-07**: El tutor debe configurar y administrar su propia disponibilidad futura.
- **RF-08**: El estudiante debe consultar tutores y sus horarios futuros disponibles.
- **RF-09**: El estudiante debe solicitar citas con tutor, fecha, horario, modalidad y motivo.
- **RF-10**: El sistema debe generar un identificador y folio unicos para cada cita.
- **RF-11**: El tutor asignado debe confirmar citas solicitadas o reprogramadas.
- **RF-12**: El estudiante y el tutor deben cancelar citas futuras conforme a sus permisos.
- **RF-13**: El tutor debe proponer una nueva fecha y horario para una cita reprogramada.
- **RF-14**: El sistema debe impedir conflictos de horario de tutor y estudiante.
- **RF-15**: El tutor debe registrar asistencia o inasistencia de citas confirmadas.
- **RF-16**: El tutor debe registrar tema, descripcion, resultado y observaciones opcionales de una
  sesion realizada.
- **RF-17**: El tutor debe crear acuerdos vinculados a una tutoria.
- **RF-18**: El tutor debe actualizar el estado y seguimiento de acuerdos.
- **RF-19**: El estudiante debe registrar una justificacion de inasistencia y evidencia opcional.
- **RF-20**: El tutor asignado o coordinador autorizado para el programa debe aprobar o rechazar
  justificaciones pendientes.
- **RF-21**: Los usuarios deben consultar historiales conforme a sus permisos.
- **RF-22**: El tutor debe consultar su agenda de citas.
- **RF-23**: El coordinador debe consultar indicadores de sus programas asignados por periodo,
  programa y tutor.
- **RF-24**: El coordinador debe generar reportes de sus programas asignados, filtrados por periodo,
  programa, tutor, estudiante y estado.
- **RF-25**: El coordinador debe exportar reportes filtrados en CSV.
- **RF-26**: El administrador debe administrar usuarios, roles, activacion y desactivacion.
- **RF-27**: El sistema debe registrar operaciones relevantes en una bitacora de auditoria.
- **RF-28**: El sistema debe mostrar a cada usuario el panel correspondiente a su rol; el panel del
  administrador debe incluir accesos directos a todas las funciones que tiene autorizadas.
- **RF-29**: El sistema debe mostrar citas proximas en los paneles correspondientes.

### Reglas de Negocio

- **RN-01**: El correo institucional es unico.
- **RN-02**: La matricula de estudiante es unica.
- **RN-03**: El numero de empleado de tutor es unico.
- **RN-04**: Toda cita nueva inicia como `Solicitada`.
- **RN-05**: Una cita solo se reserva en disponibilidad activa del tutor.
- **RN-06**: Un tutor no tiene dos citas activas en el mismo intervalo.
- **RN-07**: Un estudiante no tiene dos citas activas en el mismo intervalo.
- **RN-08**: Una cita se solicita con al menos 24 horas de anticipacion.
- **RN-08a**: Una cita dura exactamente 30 minutos, inicia y termina el mismo dia, y se asigna
  automaticamente al periodo academico activo que contiene su fecha. Si no existe, el sistema crea
  el cuatrimestre del ano correspondiente; si existe pero esta inactivo, lo reactiva.
- **RN-09**: El estudiante cancela hasta 12 horas antes de la cita.
- **RN-10**: Solo una cita `Confirmada` puede pasar a `Realizada` o `Inasistencia`.
- **RN-11**: Una cita tiene como maximo una tutoria.
- **RN-12**: Una tutoria realizada incluye tema, descripcion y resultado.
- **RN-13**: Todo acuerdo incluye descripcion, responsable, fecha compromiso y estado.
- **RN-14**: Los estados de acuerdo son `Pendiente`, `En proceso`, `Cumplido` y `Vencido`.
- **RN-15**: Un acuerdo no concluido despues de su fecha compromiso se considera `Vencido`.
- **RN-16**: Una justificacion se registra dentro de tres dias habiles posteriores a la inasistencia.
- **RN-17**: Toda justificacion inicia como `Pendiente de revision`.
- **RN-18**: Una justificacion se resuelve una sola vez.
- **RN-19**: Los registros historicos no se eliminan fisicamente.
- **RN-20**: Un usuario inactivo no inicia sesion ni crea operaciones.
- **RN-21**: Indicadores y reportes usan solo el periodo seleccionado.
- **RN-22**: Las fechas y horas se presentan en la zona horaria institucional. Los horarios de
  disponibilidad no se convierten a la zona local del navegador al mostrarse.
- **RN-23**: El alta de estudiantes y tutores requiere una confirmacion de contrasena identica a la
  contrasena capturada; si no coincide, no se crea la cuenta.

### Estados de Cita

Los estados son `Solicitada`, `Confirmada`, `Reprogramada`, `Realizada`, `Inasistencia` y
`Cancelada`. Las transiciones permitidas son:

- `Solicitada` a `Confirmada`, `Reprogramada` o `Cancelada`.
- `Reprogramada` a `Confirmada` o `Cancelada`.
- `Confirmada` a `Realizada`, `Inasistencia`, `Reprogramada` o `Cancelada`.

`Realizada`, `Inasistencia` y `Cancelada` son terminales para el flujo ordinario.

### Requisitos No Funcionales

- **RNF-01**: El 95 % de las consultas se completa en menos de dos segundos.
- **RNF-02**: Los reportes de hasta 50,000 registros se generan en menos de diez segundos.
- **RNF-03**: La interfaz es utilizable desde 360 pixeles de ancho y en las dos versiones mas
  recientes de Chrome, Edge y Firefox.
- **RNF-04**: Las vistas principales cumplen WCAG 2.1 nivel AA y los textos estan inicialmente en
  espanol.
- **RNF-05**: Los formularios conservan la informacion capturada ante errores de validacion.
- **RNF-11**: Todo formulario muestra mensajes de error comprensibles para validaciones y reglas de
   negocio, sin exponer detalles internos.
- **RNF-12**: El documento OpenAPI se genera correctamente en desarrollo y los errores internos de
  su generación se registran con `traceId`, sin exponer detalles al cliente.
- **RNF-06**: Las contrasenas no se almacenan en texto plano y la comunicacion en produccion es
  segura.
- **RNF-07**: La bitacora registra usuario, fecha y hora, accion, entidad afectada, resultado y
  referencia de seguimiento, sin datos sensibles.
- **RNF-08**: Las reglas de negocio criticas tienen al menos 80 % de cobertura automatizada.
- **RNF-09**: Las reservaciones y reprogramaciones mantienen consistencia ante solicitudes
  simultaneas.
- **RNF-10**: Se realizan respaldos diarios y se valida periodicamente la restauracion.

### Entidades Funcionales Principales

- **Usuario**: Persona con correo institucional, estado de acceso y rol principal.
- **Asignacion de coordinacion**: Relacion que determina los programas academicos cuya informacion
  puede consultar y administrar un coordinador.
- **Estudiante**: Usuario con matricula e informacion academica, vinculado a un programa.
- **Tutor**: Usuario con numero de empleado, programa academico y disponibilidad.
- **Programa academico**: Catalogo institucional que agrupa estudiantes y tutores.
- **Periodo academico**: Intervalo institucional identificado por cuatrimestre y anio, usado para
  organizar consultas, indicadores y reportes.
- **Disponibilidad**: Bloque futuro activo o inactivo en el que un tutor puede atender.
- **Cita**: Solicitud de atencion con folio, horario, modalidad, motivo, estado, estudiante y tutor.
- **Tutoria**: Registro unico de una sesion realizada, con tema, descripcion y resultado.
- **Acuerdo**: Compromiso derivado de una tutoria, con responsable, fecha y estado.
- **Justificacion**: Solicitud de revision de una inasistencia, con motivo, evidencia y resolucion.
- **Auditoria**: Registro historico de una operacion relevante, su responsable, resultado y fecha.

## Criterios de Exito

### Resultados Medibles

- **SC-01**: Al menos 95 % de las citas se registran sin intervencion administrativa.
- **SC-02**: El 100 % de las citas tiene identificador, folio y estado.
- **SC-03**: El 100 % de las tutorias realizadas conserva un historial consultable.
- **SC-04**: El 100 % de los acuerdos conserva responsable, fecha compromiso y estado.
- **SC-05**: No existen citas activas superpuestas para un mismo tutor o estudiante.
- **SC-06**: Los coordinadores generan reportes sin procesar hojas de calculo manualmente.
- **SC-07**: El tiempo de preparacion de reportes se reduce al menos 80 % frente al proceso manual
  actual.
- **SC-08**: Los usuarios completan los flujos principales sin capacitacion tecnica especializada.

## Supuestos y Ambiguedades

- El MVP se usa inicialmente en una sola universidad y todos los usuarios tienen correo institucional.
- Cada usuario tiene un solo rol principal; la universidad proporciona los programas y periodos.
- Los tutores administran su propia disponibilidad.
- Una cita puede ser presencial o virtual. Para la modalidad virtual, el tutor proporciona un enlace;
  el sistema no genera ni hospeda videollamadas.
- La exportacion inicial se limita a CSV.
- Los cambios futuros preservan la consulta de registros historicos existentes.
- Cada coordinador consulta indicadores, reportes, justificaciones e informacion de tutorias solo
  para los programas academicos que tiene asignados.
