<!--
Sync Impact Report
- Version change: 1.1.1 -> 1.1.2
- Modified principles: III. Experiencia de Usuario.
- Added sections: doce principios, restricciones tecnologicas y de alcance, definicion de terminado y gobernanza.
- Removed sections: ninguno.
- Follow-up TODOs: ninguno.
-->
# Constitucion del Sistema Integral para la Gestion de Tutorías Universitarias

## Principios Fundamentales

### I. Simplicidad
El sistema DEBE usar la solucion mas sencilla que cumpla correctamente los requisitos. Se DEBEN
evitar arquitecturas, patrones, abstracciones, dependencias y funcionalidades fuera del alcance
aprobado. Cada clase, metodo y componente DEBE tener una responsabilidad identificable; la logica
duplicada DEBE eliminarse.

- Se DEBEN preferir componentes pequenos, claros y faciles de modificar, y usar capacidades de la
  plataforma antes de introducir dependencias externas.
- Se DEBE implementar primero el flujo principal y despues los casos secundarios.
- Las decisiones tecnicas complejas DEBEN justificarse en el plan de la funcionalidad.
- El MVP NO DEBE usar microservicios, CQRS, eventos distribuidos ni infraestructura adicional.

### II. Mantenibilidad
El codigo DEBE ser comprensible para desarrolladores que no participaron en su creacion. La
solucion DEBE usar C# y ASP.NET Core con arquitectura por capas: Domain, Application,
Infrastructure y Presentation.

- Domain contiene entidades, enumeraciones y reglas de negocio; NO DEBE depender de
  Infrastructure ni de Presentation.
- Application contiene casos de uso, DTO, validaciones e interfaces. Infrastructure contiene
  Entity Framework Core, SQLite, identidad, archivos y auditoria. Presentation contiene la API
  REST y la interfaz web.
- La logica de negocio NO DEBE implementarse directamente en controladores, endpoints o vistas;
  DEBE centralizarse en Domain o Application.
- Se DEBEN usar nombres descriptivos, metodos cortos de un solo proposito e inyeccion de
  dependencias. No se DEBE introducir una abstraccion sin una necesidad real y comprobable.
- Solo se DEBEN documentar decisiones o comportamientos no evidentes. Los contratos OpenAPI,
  migraciones y pruebas DEBEN mantenerse actualizados.
- Las dependencias DEBEN tener mantenimiento activo y una finalidad justificada.

### III. Experiencia de Usuario
El sistema DEBE simplificar las tutorias para estudiantes, tutores, coordinadores y administradores.
La interfaz inicial DEBE estar en espanol, utilizar textos claros y no requerir que el usuario
conozca la estructura interna del sistema.

- Cada pantalla DEBE mostrar solo las acciones del rol actual y conservar una navegacion consistente.
  Las acciones principales DEBEN ser faciles de encontrar.
- El administrador DEBE disponer de una pagina de inicio con accesos directos a todas las funciones
  que tiene autorizadas, sin exponer acciones de otros roles.
- El panel administrativo DEBE requerir autenticacion y el rol Administrador en el servidor; ocultar
  enlaces en la interfaz no constituye autorizacion.
- Toda sesion autenticada DEBE ofrecer un control visible de cierre de sesion que invalide la sesion
  actual y redirija al usuario al inicio de sesion.
- Un estudiante DEBE poder solicitar una cita en un maximo de cinco interacciones principales.
  Los formularios SOLO DEBEN solicitar informacion necesaria.
- Todos los campos DEBEN tener etiquetas y validaciones comprensibles. Los errores DEBEN indicar
  que ocurrio y como corregirlo; los exitos DEBEN tener confirmacion visible.
- Las acciones destructivas o dificilmente reversibles DEBEN pedir confirmacion. Los datos
  capturados DEBEN conservarse ante errores de validacion.
- La agenda DEBE mostrar fecha, horario, disponibilidad y estado con claridad. Los estados DEBEN
  expresarse mediante texto, no solo por color.
- La interfaz DEBE adaptarse desde 360 pixeles de ancho y las vistas principales DEBEN cumplir
  WCAG 2.1 nivel AA.

### IV. Desarrollo Guiado por Especificaciones
Toda funcionalidad DEBE originarse en una especificacion aprobada. Antes de implementar una
funcionalidad DEBEN existir historia de usuario, requisito funcional, reglas de negocio, criterios
de aceptacion, casos limite, pruebas relacionadas y tareas de implementacion.

- La trazabilidad minima obligatoria es: historia de usuario -> requisito -> criterio de
  aceptacion -> tarea -> prueba.
- No se DEBE implementar comportamiento que contradiga la especificacion.
- Ante un cambio de requisito, primero SE DEBEN actualizar la especificacion, el plan y las tareas
  afectadas antes de modificar la implementacion.

### V. Reglas de Negocio Centralizadas
Las reglas se DEBEN implementar una sola vez en Domain o Application. Las transiciones de estado
DEBEN validarse en el dominio y no depender de la interfaz.

- El correo institucional, la matricula de estudiante y el numero de empleado de tutor DEBEN ser
  unicos. Toda cita DEBE tener identificador y folio unicos e iniciar como `Solicitada`.
- Una cita DEBE pertenecer a disponibilidad activa del tutor. Un tutor o estudiante NO PUEDE tener
  dos citas activas en el mismo intervalo. Reservaciones y reprogramaciones DEBEN ser
  transaccionales.
- Una cita DEBE solicitarse con al menos 24 horas de anticipacion. El estudiante SOLO PUEDE
  cancelarla hasta 12 horas antes de la cita.
- Solo una cita `Confirmada` PUEDE registrarse como `Realizada` o `Inasistencia`. Una tutoria
  realizada DEBE incluir tema, descripcion y resultado; una cita SOLO PUEDE tener un registro de
  tutoria.
- Todo acuerdo DEBE incluir descripcion, responsable, fecha compromiso y estado. Los estados
  permitidos son `Pendiente`, `En proceso`, `Cumplido` y `Vencido`.
- La justificacion de inasistencia DEBE registrarse en un maximo de tres dias habiles e iniciar como
  `Pendiente de revision`.
- Las tutorias, acuerdos y auditorias NO DEBEN eliminarse fisicamente.

### VI. Seguridad y Privacidad
La seguridad DEBE integrarse desde el inicio sin complicar innecesariamente la experiencia de
usuario. Las contrasenas NUNCA DEBEN almacenarse en texto plano; se DEBEN usar los mecanismos
seguros de autenticacion de ASP.NET Core.

- Cada operacion DEBE autorizarse por rol. Un estudiante SOLO PUEDE consultar su informacion y un
  tutor SOLO PUEDE administrar sus tutorias. Los reportes globales SON exclusivos de coordinadores
  y administradores.
- Se DEBE usar HTTPS en produccion. Los secretos NO DEBEN almacenarse en el repositorio y toda
  entrada de usuario DEBE validarse.
- Los archivos SOLO PUEDEN ser PDF, JPG o PNG de hasta 5 MB; se DEBEN validar extension, tipo de
  contenido y tamano.
- Los errores NO DEBEN revelar informacion interna. Las bitacoras NO DEBEN registrar contrasenas,
  tokens ni informacion sensible, y DEBEN registrar operaciones relevantes para auditoria.

### VII. API Simple y Consistente
La API DEBE ser predecible y facil de usar. DEBE usar JSON, el prefijo `/api/v1`, OpenAPI y Swagger.

- Las respuestas DEBEN usar los codigos HTTP correspondientes. Los errores DEBEN usar Problem
  Details con estructura uniforme e incluir `traceId`.
- Las colecciones DEBEN paginarse. Todas las fechas DEBEN almacenarse en UTC.
- No se DEBEN crear endpoints redundantes ni exponer entidades de persistencia. Los DTO SOLO DEBEN
  usarse para proteger el contrato o simplificar el intercambio de datos.
- Todo cambio incompatible DEBE publicarse en una nueva version de la API.

### VIII. Persistencia Sencilla
El MVP DEBE usar SQLite mediante Entity Framework Core. Las relaciones, restricciones e indices
DEBEN declararse en las configuraciones de Entity Framework Core, y las migraciones DEBEN
conservarse en el repositorio.

- Las operaciones que puedan generar conflictos DEBEN usar transacciones.
- No se DEBEN implementar repositorios genericos cuando Entity Framework Core cubra la necesidad.
  Se DEBEN evitar consultas innecesariamente complejas y usar consultas sin seguimiento para solo
  lectura cuando corresponda.
- La informacion historica NO DEBE eliminarse fisicamente. Se DEBEN realizar respaldos diarios y
  validar periodicamente el procedimiento de restauracion.
- Si SQLite deja de satisfacer concurrencia o volumen, se PODRA migrar a SQL Server o PostgreSQL
  sin modificar las reglas de dominio.

### IX. Pruebas Enfocadas en Valor
Las pruebas DEBEN proteger comportamientos importantes sin complejidad innecesaria. Las reglas
criticas DEBEN alcanzar al menos 80 % de cobertura.

- Se DEBEN crear pruebas unitarias de reglas de negocio y validaciones importantes; pruebas de
  integracion de endpoints y persistencia; y pruebas de autorizacion por rol.
- Se DEBEN probar conflictos de horario, transiciones de estado, criterios de aceptacion,
  concurrencia de reservaciones y rendimiento de consultas y reportes.
- La prioridad es: reglas de negocio criticas, seguridad y permisos, agenda y conflictos, registro
  y seguimiento de tutorias, indicadores y reportes, y casos secundarios.
- Las pruebas NO DEBEN depender de orden de ejecucion ni de datos externos inestables. No se DEBEN
  eliminar pruebas para ocultar defectos.

### X. Rendimiento Proporcional
El rendimiento DEBE cumplir objetivos medibles sin optimizacion prematura ni sacrificio de claridad
sin una mejora demostrada.

- El 95 % de las consultas DEBE responder en menos de dos segundos.
- Los reportes de hasta 50,000 registros DEBEN generarse en menos de diez segundos.
- Las colecciones DEBEN paginarse y las consultas de indicadores DEBEN evitar cargar registros
  innecesarios.
- Toda optimizacion DEBE basarse en mediciones.

### XI. Observabilidad Minima Necesaria
El sistema DEBE proporcionar informacion suficiente para diagnosticar problemas sin construir una
infraestructura compleja de observabilidad para el MVP.

- Cada registro relevante DEBE incluir fecha y hora UTC, nivel, operacion, usuario responsable
  cuando corresponda, entidad afectada, resultado y `traceId`.
- Los registros DEBEN facilitar el diagnostico sin exponer informacion sensible.

### XII. Definicion de Terminado
Una historia de usuario SOLO esta terminada cuando cumple requisitos, reglas de negocio, criterios
de aceptacion y casos limite; cuenta con las pruebas necesarias; respeta permisos por rol; y
mantiene una experiencia clara, trazable y sin duplicacion de logica.

- Debe mantener la separacion por capas, actualizar OpenAPI, migraciones cuando correspondan y
  auditoria cuando aplique.
- Debe compilar sin errores y superar todas las pruebas automatizadas.

## Restricciones Tecnologicas y de Alcance

La solucion DEBE utilizar C#, ASP.NET Core, Entity Framework Core, SQLite, arquitectura por capas,
API REST, OpenAPI, Swagger, Git, GitHub y pruebas automatizadas.

El MVP NO DEBE incluir aplicacion movil nativa, microservicios, videollamadas, firma electronica,
pagos, integraciones con calendarios externos o sistemas escolares, mensajes SMS o WhatsApp,
inteligencia artificial ni operacion sin conexion.

## Cumplimiento y Trazabilidad

Cada especificacion, plan, tarea, implementacion y prueba DEBE comprobar cumplimiento de esta
constitucion. Los planes DEBEN justificar decisiones complejas y las revisiones DEBEN comprobar las
restricciones tecnologicas, de seguridad, calidad, experiencia y trazabilidad aplicables.

Las excepciones DEBEN documentar el principio afectado, la justificacion, alternativas consideradas,
impacto tecnico, impacto para el usuario y medidas de mitigacion antes de su aprobacion.

## Gobernanza

Esta constitucion prevalece sobre planes tecnicos, tareas e implementacion. Ante alternativas
tecnicamente validas, se DEBE elegir, en este orden, la mas sencilla de comprender, la de menos
dependencias, la mas facil de mantener, la que ofrezca mejor experiencia de usuario y la que cumpla
seguridad y calidad.

Toda enmienda DEBE documentarse, aprobarse y actualizar la version segun versionado semantico:
MAJOR para eliminaciones o redefiniciones incompatibles de principios, MINOR para principios o
secciones nuevas o ampliaciones materiales, y PATCH para aclaraciones sin cambio normativo. La
ratificacion original se conserva y la fecha de ultima enmienda se actualiza en cada cambio.

Cada especificacion, plan, tarea y revision DEBE verificar el cumplimiento de esta constitucion.
Las excepciones aprobadas DEBEN permanecer trazables junto con la funcionalidad afectada.

**Version**: 1.1.2 | **Ratificada**: 2026-08-15 | **Ultima enmienda**: 2026-08-16 | **Estado**: Pendiente de aprobacion
